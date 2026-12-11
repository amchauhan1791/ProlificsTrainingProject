using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Math;
using Microsoft.AspNetCore.Http;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.B2BPortal.Services.Search;
public class AlgoliaClient : IAlgoliaClient
{
    #region Fields
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
    protected readonly B2BSearchSettings _searchSettings;
    protected readonly HttpClient _httpClient;
    protected readonly ILogger _logger;
    #endregion

    #region Ctor
    public AlgoliaClient(B2BSearchSettings searchSettings,
        HttpClient httpClient,
        ILogger logger) 
    {
        _searchSettings = searchSettings;
        _httpClient = httpClient;
        _logger = logger;
    }
    #endregion

    #region Utilities
    protected IList<string> GetHosts(bool write) 
    {
        if (!string.IsNullOrWhiteSpace(_searchSettings.HostOverride))
            return new List<string> { _searchSettings.HostOverride.TrimEnd('/') };

        var appId = _searchSettings.ApplicationId.Trim();
        var first = write ? $"https://{appId}.algolia.net" : $"https://{appId}-dsn.algolia.net";

        return new List<string> { first, $"https://{appId}-1.algolianet.com", $"https://{appId}-2.algolianet.com", $"https://{appId}-3.algolianet.com" };
    }

    protected static string ReadError(string body) 
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            if (document.RootElement.TryGetProperty("message", out var message))
                return message.GetString();
        }
        catch (JsonException)
        {
        }

        return string.IsNullOrWhiteSpace(body) ? "(no details)" : body[..Math.Min(body.Length, 300)];
    }

    protected TimeSpan WriteTimeout => TimeSpan.FromSeconds(30);
    protected static string IndexPath(string indexName) => $"/1/indexes/{Uri.EscapeDataString(indexName)}";

    protected async Task<long> BatchAsync(string indexName, IEnumerable<object> requests) 
    {
        var response = await SendAsync<AlgoliaTaskResponse>(HttpMethod.Post, $"{IndexPath(indexName)}/batch", new { requests }, write: true, WriteTimeout);

        return response.TaskId;
    }

    public async Task<T> SendAsync<T>(HttpMethod method, string path, object body, bool write, TimeSpan timeout, int maxHosts = int.MaxValue)
    {
        if (!IsConfigured)
            throw new AlgoliaException("Algolia is not configured (B2B Portal > Search (Algolia))");

        AlgoliaException lastError = null;
        foreach (var host in GetHosts(write).Take(maxHosts))
        {
            using var request = new HttpRequestMessage(method, host + path);
            request.Headers.Add("X-Algolia-Application-Id", _searchSettings.ApplicationId);
            request.Headers.Add("X-Algolia-API-Key", write ? _searchSettings.AdminApiKey : _searchSettings.SearchApiKey);

            if (body is not null)
                request.Content = JsonContent.Create(body, body.GetType(), options: JsonOptions);

            using var cancellation = new CancellationTokenSource(timeout);
            try
            {
                using var response = await _httpClient.SendAsync(request, cancellation.Token);
                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellation.Token);

                var error = ReadError(await response.Content.ReadAsStringAsync(cancellation.Token));
                lastError = new AlgoliaException($"Algolia {method} {path} returned {(int)response.StatusCode}: {error}", (int)response.StatusCode);
                if ((int)response.StatusCode < 500)
                    throw lastError;
            }
            catch (OperationCanceledException ex)
            {
                lastError = new AlgoliaException($"Algolia {method} {path} timed out after {timeout.TotalMicroseconds:0} ms on {host}", null, ex);
            }
            catch (HttpRequestException ex)
            {
                lastError = new AlgoliaException($"Algolia {method} {path} failed on {host}: {ex.Message}", null, ex);
            }

            await _logger.WarningAsync($"B2B Portal search: {lastError.Message}. Trying the next host.");
        }

        throw lastError ?? new AlgoliaException("No Algolia host available");
    }
    #endregion

    #region Methods
    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_searchSettings.ApplicationId) &&
        !string.IsNullOrWhiteSpace(_searchSettings.SearchApiKey) &&
        !string.IsNullOrWhiteSpace(_searchSettings.AdminApiKey) &&
        !string.IsNullOrWhiteSpace(_searchSettings.IndexName);

    public async Task<long> SetSettingsAsync(string indexName) 
    {
        var settings = new
        {
            searchableAttributes = new[] { "name", "localizedName", "sku", "manufacturerPartNumber", "categories", "manufacturers", "unordered(shortDescription)" },
            customRanking = new[] { "desc(markAsNew)", "asc(displayOrder)"},
            attributesForFaceting = new[] { "filterOnly(storeIds)", "filterOnly(roleIds)" },
            disableTypoToleranceOnAttributes = new[] { "sku", "manufacturerPartNumber"}
        };

        var response = await SendAsync<AlgoliaTaskResponse>(HttpMethod.Put, $"{IndexPath(indexName)}/settings", settings, write: true, WriteTimeout);

        return response.TaskId;
    }

    public async Task<long> SaveObjectsAsync(string indexName, IList<AlgoliaProductRecord> records) 
    {
        return await BatchAsync(indexName, records.Select(r => (object)new { action = "updateObject", body = r }));
    }

    public async Task<long> DeleteObjectsAsync(string indexName, IList<string> objectIds) 
    {
        return await BatchAsync(indexName, objectIds.Select(id => (object)new { action = "deleteObject", body = new { objectID = id } }));
    }

    public async Task<long> MoveIndexAsync(string sourceIndex, string destinationIndex) 
    {
        var response = await SendAsync<AlgoliaTaskResponse>(HttpMethod.Post, $"{IndexPath(sourceIndex)}/operation",
            new { operation = "move", destination = destinationIndex }, write: true, WriteTimeout);

        return response.TaskId;
    }

    public async Task WaitTaskAsync(string indexName, long taskId) 
    {
        for (int attempt = 0;   attempt < 60; attempt++)
        {
            var status = await SendAsync<AlgoliaTaskStatus>(HttpMethod.Get, $"{IndexPath(indexName)}/task/{taskId}", null, write: true, WriteTimeout);
            if (string.Equals(status.Status, "published", StringComparison.OrdinalIgnoreCase))
                return;

            await Task.Delay(TimeSpan.FromMilliseconds(Math.Min(200 + (attempt + 1), 2000)));
        }

        throw new AlgoliaException($"Algolia task {taskId} on {indexName} was not published in time");
    }

    public Task<AlgoliaSearchResponse> SearchAsync(string indexName, string query, string filters, int hitsPerPage, IList<string> restrictSearchableAttributes = null)
    {
        var parameters = new Dictionary<string, string>
        {
            ["query"] = query,
            ["filters"] = filters,
            ["hitsPerPage"] = hitsPerPage.ToString(),
            //only the id comes back: smaller response, nopCommerce loads the products itself
            ["attributesToRetrieve"] = "objectID",
            ["attributesToHighlight"] = string.Empty,
            ["attributesToSnippet"] = string.Empty
        };
        if (restrictSearchableAttributes?.Any() == true)
            parameters["restrictSearchableAttributes"] = string.Join(',', restrictSearchableAttributes);

        var encoded = string.Join('&', parameters.Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value ?? string.Empty)}"));
        var timeout = TimeSpan.FromMilliseconds(_searchSettings.SearchTimeoutMilliseconds > 0 ? _searchSettings.SearchTimeoutMilliseconds : 2000);

        //a shopper is waiting: try only two hosts, then let nopCommerce fall back to its SQL search
        return SendAsync<AlgoliaSearchResponse>(HttpMethod.Post, $"{IndexPath(indexName)}/query",
            new { @params = encoded }, write: false, timeout, maxHosts: 2);
    }
    #endregion
}
