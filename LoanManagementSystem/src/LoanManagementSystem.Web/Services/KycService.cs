using System.Net.Http.Json;
using System.Text.Json;
using System.Net;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Core.DTOs.Kyc;
using LoanManagementSystem.Web.Options;
using LoanManagementSystem.Core.Responses;
using LoanManagementSystem.Core.DTOs.OTP;
public class KycService
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _jsonOptions;

    public KycService(HttpClient http, JsonSerializerOptions jsonOptions)
    {
        _http = http;
        _jsonOptions = jsonOptions;
    }

    public async Task SubmitKycAsync(SubmitKycRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/kyc/submit", request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }

    public async Task<KycStatusViewDto?> GetKycStatusAsync(Guid userId)
    {
        try
        {
            var response = await _http.GetAsync($"api/kyc/status/{userId}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<KycStatusViewDto>(_jsonOptions);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }   

     public async Task<ApiResponse<string>> SendOtpAsync(Guid userId, string phoneNumber)
    {
        var response = await _http.PostAsJsonAsync("api/kyc/send-otp",
            new { userId, phoneNumber });

        return await response.Content
            .ReadFromJsonAsync<ApiResponse<string>>();
    }


    public async Task<ApiResponse<string>> VerifyOtpAsync(Guid userId, string phoneNumber, string code)
    {
        var response = await _http.PostAsJsonAsync("api/kyc/verify-otp",
            new { userId, phoneNumber, code });

        return await response.Content
            .ReadFromJsonAsync<ApiResponse<string>>();
    }


    
}
