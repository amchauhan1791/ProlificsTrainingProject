using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Nop.Plugin.Misc.B2BPortal.Models.ERP;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.B2BPortal.Services.ERP;
public class ErpClient : IErpClient
{
    #region Fields
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    protected readonly B2BPortalSettings _b2bPortalSetting;
    protected readonly HttpClient _httpClient;
    protected readonly ILogger _logger;
    #endregion

    #region Ctor
    public ErpClient(B2BPortalSettings b2bPortalSetting,
        HttpClient httpClient,
        ILogger logger) 
    {
        _b2bPortalSetting = b2bPortalSetting;
        _httpClient = httpClient;
        _logger = logger;

        if (Uri.TryCreate(b2bPortalSetting.ErpBaseUrl?.TrimEnd('/') + "/", UriKind.Absolute, out var baseAddress))
            _httpClient.BaseAddress = baseAddress;
        _httpClient.Timeout = TimeSpan.FromSeconds(b2bPortalSetting.ErpTimeoutSeconds > 0 ? b2bPortalSetting.ErpTimeoutSeconds : 10);
        _httpClient.DefaultRequestHeaders.Add(B2BPortalDefaults.ApiKeyHeader, b2bPortalSetting.WebhookApiKey ?? string.Empty);
    }
    #endregion

    #region Utitlities
    protected static bool IsTransient(HttpStatusCode statusCode) 
    {
        return statusCode == HttpStatusCode.RequestTimeout || statusCode == HttpStatusCode.TooManyRequests || (int)statusCode >= 500;
    }

    protected static string ReadError(string body) 
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            if (document.RootElement.TryGetProperty("error", out var error))
                return error.GetString();
        }
        catch (JsonException ex)
        {
        }

        return string.IsNullOrWhiteSpace(body) ? "(no details)" : body[..Math.Min(body.Length, 300)];
    }

    protected virtual async Task<T> SendAsync<T>(Func<HttpRequestMessage> createRequest, bool notFoundIsNull = false) 
    {
        if (_httpClient.BaseAddress is null)
            throw new ErpException("The ERP base URL is not configured (B2B Portal > Configure)", null, false);

        var retries = Math.Max(0, _b2bPortalSetting.ErpRetryCount);
        for (var attempt = 0; ;attempt++)
        {
            ErpException error;
            using var request = createRequest();
            try
            {
                using var response = await _httpClient.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    if (typeof(T) == typeof(string))
                        return (T)(object)await response.Content.ReadAsStringAsync();

                    return await response.Content.ReadFromJsonAsync<T>(JsonOptions);

                }

                if (response.StatusCode == HttpStatusCode.NotFound && notFoundIsNull)
                    return default;

                var body = await response.Content.ReadAsStringAsync();
                error = new ErpException($"ERP {request.Method} {request.RequestUri} returned {(int)response.StatusCode}: {ReadError(body)}",
                    (int)response.StatusCode, IsTransient(response.StatusCode));
            }
            catch (TaskCanceledException ex)
            {
                error = new ErpException($"ERP {request.Method} {request.RequestUri} timeed out after {_httpClient.Timeout.TotalSeconds:0} s", null, true, ex);
            }
            catch (HttpRequestException ex) 
            {
                error = new ErpException($"ERP {request.Method} {request.RequestUri} failed {ex.Message}", null, true, ex);
            }

            if (!error.IsTransient || attempt >= retries)
                throw error;

            //backoff: 1 s, 2 s, 4 s...
            var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt));
            await _logger.WarningAsync($"B2B Portal: {error.Message}. Retry {attempt + 1}/{retries} in {delay.TotalSeconds:0}s");
            await Task.Delay(delay);
        }
    }
    #endregion

    #region Methods
    public Task<string> PingAsync() 
    {
        return SendAsync<string>(() => new HttpRequestMessage(HttpMethod.Get, "health"));
    }

    public async Task<IList<ErpCustomer>> GetCustomersAsync(DateTime? updatedSinceUtc = null) 
    {
        var url = "api/customers" + (updatedSinceUtc.HasValue ? $"?updatedSinceUtc={updatedSinceUtc.Value:0}" : string.Empty);
        return await SendAsync<List<ErpCustomer>>(() => new HttpRequestMessage(HttpMethod.Get, url)) ?? new List<ErpCustomer>();
    }

    public Task<ErpCustomer> GetCustomerAsync(string accountNumber) 
    {
        return SendAsync<ErpCustomer>(() => new HttpRequestMessage(HttpMethod.Get, $"api/customer/{Uri.EscapeDataString(accountNumber)}"), notFoundIsNull: true);
    }
    public Task<ErpCreateOrderResponse> CreateOrderAsync(ErpCreateOrderRequest request) 
    {
        return SendAsync<ErpCreateOrderResponse>(() => new HttpRequestMessage(HttpMethod.Post, "api/orders")
        {
            Content = JsonContent.Create(request, options: JsonOptions)
        });
    }
    #endregion
}
