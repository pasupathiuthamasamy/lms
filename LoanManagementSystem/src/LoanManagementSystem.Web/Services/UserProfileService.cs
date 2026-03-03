using System.Net.Http.Json;
using System.Text.Json;
using LoanManagementSystem.Core.DTOs.Kyc;
using LoanManagementSystem.Core.DTOs.User;
using LoanManagementSystem.Web.Options;

namespace LoanManagementSystem.Web.Services
{
    public class UserProfileService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions;

        public UserProfileService(HttpClient http, JsonSerializerOptions jsonOptions)
        {
            _http = http;
            _jsonOptions = jsonOptions;
        }

        public async Task<UserProfileDto?> GetUserProfileAsync(Guid userId)
        {
            try
            {
                return await _http.GetFromJsonAsync<UserProfileDto>(
                    $"api/User/{userId}",
                    _jsonOptions
                );
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error fetching user profile: {ex}");
                return null;
            }
        }

        public async Task<bool> UpdateAddressAsync(Guid userId, UpdateAddressDto dto)
        {
            var response = await _http.PutAsJsonAsync($"api/User/{userId}/address", dto);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateProfilePictureAsync(
            Guid userId,
            Stream fileStream,
            string fileName,
            string contentType
        )
        {
            using var content = new MultipartFormDataContent();

            var fileContent = new StreamContent(fileStream);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(
                contentType
            );

            content.Add(fileContent, "file", fileName);

            var response = await _http.PutAsync($"api/User/{userId}/profile-picture", content);

            return response.IsSuccessStatusCode;
        }

        public async Task UpdateProfileImageAsync(UpdateProfileImageDto dto)
        {
            await _http.PostAsJsonAsync("api/user/profile-image", dto);
        }

        public async Task<KycStatusDto?> GetKycProfileStatusAsync(Guid userId)
        {
            try
            {
                var response = await _http.GetAsync($"api/Kyc/profile-status/{userId}");

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    // KYC not submitted – valid scenario
                    return null;
                }

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<KycStatusDto>(_jsonOptions);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching KYC status: {ex}");
                return null;
            }
        }
    }
}
