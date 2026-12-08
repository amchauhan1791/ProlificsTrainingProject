using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Services.Authentication.External;

namespace Nop.Plugin.Misc.B2BPortal.Infrastructure;
public class B2BSsoAuthenticationRegistrar : IExternalAuthenticationRegistrar
{
    public void Configure(AuthenticationBuilder builder)
    {
        builder.AddOAuth(B2BPortalDefaults.AuthenticationScheme, options => 
        {
            var settings = EngineContext.Current.Resolve<B2BSsoSettings>();

            options.ClientId = string.IsNullOrEmpty(settings?.ClientId) ? "not-configured" : settings.ClientId;
            options.ClientSecret = string.IsNullOrEmpty(settings?.ClientSecret) ? "not-configured" : settings.ClientSecret;
            options.AuthorizationEndpoint = string.IsNullOrEmpty(settings?.AuthorizationEndpoint) ? "https://localhost/token" : settings.AuthorizationEndpoint;
            options.TokenEndpoint = string.IsNullOrEmpty(settings?.TokenEndpoint) ? "https://localhost/token" : settings.TokenEndpoint;
            options.UserInformationEndpoint = settings?.UserInfoEndpoint;

            options.CallbackPath = B2BPortalDefaults.CallbackPath;
            options.UsePkce = true;
            options.SaveTokens = true;

            options.Scope.Clear();

            foreach (var scope in (settings?.Scopes ?? "openid profile email").Split(' ', StringSplitOptions.RemoveEmptyEntries))
                options.Scope.Add(scope);

            options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            options.CorrelationCookie.SameSite = SameSiteMode.Lax;

            options.ClaimActions.MapJsonKey(ClaimTypes.NameIdentifier, "sub");
            options.ClaimActions.MapJsonKey(ClaimTypes.Email, "email");
            options.ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
            options.ClaimActions.MapJsonKey(ClaimTypes.GivenName, "given_name");
            options.ClaimActions.MapJsonKey(ClaimTypes.Surname, "family_name");

            options.Events = new OAuthEvents
            {
                //the access token is here: call userinfo and turn the JSON into claims
                OnCreatingTicket = async context =>
                {
                    if (string.IsNullOrEmpty(context.Options.UserInformationEndpoint))
                        return;

                    using var request = new HttpRequestMessage(HttpMethod.Get, context.Options.UserInformationEndpoint);
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", context.AccessToken);
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    using var response = await context.Backchannel.SendAsync(request, context.HttpContext.RequestAborted);
                    response.EnsureSuccessStatusCode();

                    using var user = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                    context.RunClaimActions(user.RootElement);
                },

                //user cancelled or the identity provider returned an error: back to the nopCommerce login page
                OnRemoteFailure = context =>
                {
                    context.HandleResponse();
                    var errorUrl = context.Properties?.GetString(B2BPortalDefaults.ErrorCallbackKey) ?? "/login";
                    context.Response.Redirect(errorUrl);

                    return Task.CompletedTask;
                }
            };

        });
    }
}
