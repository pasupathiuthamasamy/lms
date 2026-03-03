using System.Net.Http.Json;
using System.Text.Json;
using LoanManagementSystem.Core.DTOs.Auth;
using LoanManagementSystem.Core.Responses;
using LoanManagementSystem.Web.Auth.Services;

namespace LoanManagementSystem.Web.Services;

public class AuthApiService
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly AuthStateService _authState;
    private readonly AuthStorage _storage;

    public AuthApiService(
        HttpClient http,
        JsonSerializerOptions jsonOptions,
        AuthStateService authState,
        AuthStorage storage
    )
    {
        _http = http;
        _jsonOptions = jsonOptions;
        _authState = authState;
        _storage = storage;
    }

    public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request)
    {
        var res = await _http.PostAsJsonAsync("api/auth/login", request);
        var resContent = await res.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>(
            _jsonOptions
        );

        if (resContent == null)
        {
            return ApiResponse<LoginResponseDto>.FailureResponse(
                new ApiError("Auth.InvalidResponse", "Invalid response from server.")
            );
        }

        if (resContent.Success && resContent.Data != null)
        {
            var result = resContent.Data;
            await _storage.Save(result.AccessToken, result.UserId, result.Role);
            _authState.SetAuth(result.UserId, result.Role);
        }
        return resContent;
    }

    public async Task<ApiResponse<LoginResponseDto>> SignupCustomerAsync(SignUpRequestDto request)
    {
        var res = await _http.PostAsJsonAsync("api/auth/signup/customer", request);
        var resContent = await res.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>(
            _jsonOptions
        );

        if (resContent == null)
        {
            return ApiResponse<LoginResponseDto>.FailureResponse(
                new ApiError("Auth.InvalidResponse", "Invalid response from server.")
            );
        }

        if (resContent.Success && resContent.Data != null)
        {
            var result = resContent.Data;
            await _storage.Save(result.AccessToken, result.UserId, result.Role);
            _authState.SetAuth(result.UserId, result.Role);
        }

        return resContent;
    }

    public async Task<ApiResponse<LoginResponseDto>> RefreshAsync()
    {
        var response = await _http.PostAsync("api/auth/refresh", null);
        return await ReadResponseAsync<LoginResponseDto>(response);
    }

    public async Task LogoutAsync()
    {
        await _http.PostAsync("api/auth/logout", null);
        await _storage.Clear();
        _authState.Logout();
    }

    private async Task<ApiResponse<T>> ReadResponseAsync<T>(HttpResponseMessage response)
    {
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(_jsonOptions);
        if (apiResponse != null)
        {
            return apiResponse;
        }

        return ApiResponse<T>.FailureResponse(
            new ApiError("Auth.Unexpected", "Unexpected response from server.")
        );
    }
}
