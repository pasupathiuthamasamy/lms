using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LoanManagementSystem.Core.DTOs.Auth;
using LoanManagementSystem.Core.Responses;
using LoanManagementSystem.Web.Auth.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace LoanManagementSystem.Web.Services;

public class AuthTokenHandler : DelegatingHandler
{
    private readonly AuthStorage _storage;
    private readonly AuthStateService _authState;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly NavigationManager _navigation;

    private static readonly SemaphoreSlim _refreshLock = new(1, 1);
    private static volatile bool _isRedirecting;

    private static void SetRedirecting(bool value)
    {
        _isRedirecting = value;
    }

    public AuthTokenHandler(
        AuthStorage storage,
        AuthStateService authState,
        JsonSerializerOptions jsonOptions,
        NavigationManager navigation
    )
    {
        _storage = storage;
        _authState = authState;
        _jsonOptions = jsonOptions;
        _navigation = navigation;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        if (_isRedirecting)
            throw new OperationCanceledException("Redirecting due to auth failure.");

        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        var token = await _storage.GetAccessToken();
        if (request.Headers.Authorization == null && !string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (
            response.StatusCode == HttpStatusCode.Unauthorized
            && !IsAuthEndpoint(request.RequestUri)
        )
        {
            var newToken = await TryRefreshTokenAsync(request, cancellationToken);

            if (!string.IsNullOrWhiteSpace(newToken))
            {
                var retry = await CloneRequestAsync(request);
                retry.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
                retry.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
                response = await base.SendAsync(retry, cancellationToken);
            }
        }

        if (!IsAuthEndpoint(request.RequestUri) && !_isRedirecting)
        {
            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                SetRedirecting(true);
                _navigation.NavigateTo("/forbidden", forceLoad: true);
                throw new OperationCanceledException("Redirecting to forbidden page.");
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                SetRedirecting(true);
                await _storage.Clear();
                _authState.Logout();
                _navigation.NavigateTo("/unauthorized", forceLoad: false);
                throw new OperationCanceledException("Redirecting to unauthorized page.");
            }
        }

        return response;
    }

    private async Task<string?> TryRefreshTokenAsync(
        HttpRequestMessage originalRequest,
        CancellationToken cancellationToken
    )
    {
        await _refreshLock.WaitAsync(cancellationToken);
        try
        {
            var currentToken = await _storage.GetAccessToken();
            var requestToken = originalRequest.Headers.Authorization?.Parameter;

            if (!string.IsNullOrWhiteSpace(currentToken) && currentToken != requestToken)
            {
                return currentToken;
            }

            var baseUri = new Uri(originalRequest.RequestUri!.GetLeftPart(UriPartial.Authority));
            var refreshRequest = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri(baseUri, "api/auth/refresh")
            );
            refreshRequest.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            var response = await base.SendAsync(refreshRequest, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var apiResponse = await response.Content.ReadFromJsonAsync<
                    ApiResponse<LoginResponseDto>
                >(_jsonOptions, cancellationToken);

                if (apiResponse is { Success: true, Data: not null })
                {
                    var data = apiResponse.Data;
                    await _storage.Save(data.AccessToken, data.UserId, data.Role);
                    _authState.SetAuth(data.UserId, data.Role);
                    return data.AccessToken;
                }
            }

            await _storage.Clear();
            _authState.Logout();

            return null;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private static bool IsAuthEndpoint(Uri? uri)
    {
        if (uri is null)
            return false;

        var path = uri.AbsolutePath;
        return path switch
        {
            _ when path.Contains("/api/auth/refresh", StringComparison.OrdinalIgnoreCase) => true,
            _ when path.Contains("/api/auth/login", StringComparison.OrdinalIgnoreCase) => true,
            _ when path.Contains("/api/auth/signup", StringComparison.OrdinalIgnoreCase) => true,
            _ => false,
        };
    }

    private static async Task<HttpRequestMessage> CloneRequestAsync(HttpRequestMessage request)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri);

        if (request.Content != null)
        {
            var body = await request.Content.ReadAsByteArrayAsync();
            clone.Content = new ByteArrayContent(body);

            foreach (var header in request.Content.Headers)
            {
                clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        foreach (var header in request.Headers)
        {
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        foreach (var prop in request.Options)
        {
            clone.Options.TryAdd(prop.Key, prop.Value);
        }

        return clone;
    }
}
