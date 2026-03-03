using System.Net.Http.Json;
using System.Text.Json;
using LoanManagementSystem.Core.DTOs.User;
public class UserApiService
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _jsonOptions;

    public UserApiService(HttpClient http, JsonSerializerOptions jsonOptions)
    {
        _http = http;
        _jsonOptions = jsonOptions;
    }

    public async Task<UserBasicInfoDto?> GetBasicUserInfoAsync(Guid userId)
    {
        return await _http.GetFromJsonAsync<UserBasicInfoDto>(
            $"api/user/{userId}/basic-info", _jsonOptions
        );
    }

     public async Task<UserProfileDto?> GetUserProfileAsync(Guid userId)
        {
            return await _http.GetFromJsonAsync<UserProfileDto>($"api/UserProfile/{userId}", _jsonOptions);
        }



        public async Task<List<UserLoanDto>> GetUserLoanApplicationsAsync(Guid userId)
        {
            return await _http.GetFromJsonAsync<List<UserLoanDto>>($"api/user/{userId}/loans", _jsonOptions) ?? new List<UserLoanDto>();
        }
        public async Task<bool> UpdateAddressAsync(Guid userId, UpdateAddressDto dto)
        {
            var response = await _http.PutAsJsonAsync($"api/User/{userId}/address",dto);
            return response.IsSuccessStatusCode;    }
 

}
