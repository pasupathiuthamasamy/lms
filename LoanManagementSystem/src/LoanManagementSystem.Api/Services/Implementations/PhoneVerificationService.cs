using ErrorOr;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Verify.V2.Service;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Api.Twilio;
using LoanManagementSystem.Api.Data;
using Microsoft.EntityFrameworkCore;
using Twilio.Exceptions;

namespace LoanManagementSystem.Api.Services.Implementations
{
    public class PhoneVerificationService : IPhoneVerificationService
    {
        private readonly TwilioSettings _twilioSettings;
        private readonly AppDbContext _context;

        public PhoneVerificationService(
            IOptions<TwilioSettings> twilioSettings,
            AppDbContext context)
        {
            _twilioSettings = twilioSettings.Value;
            _context = context;

            TwilioClient.Init(
                _twilioSettings.AccountSid,
                _twilioSettings.AuthToken);
        }

        public async Task<ErrorOr<string>> SendOtpAsync(Guid userId, string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return Error.Validation("Phone.Required", "Phone number is required.");

            if (!phoneNumber.StartsWith("+"))
                return Error.Validation("Phone.InvalidFormat", "Phone must be in international format.");

            try
            {
                var options = new CreateVerificationOptions(
                    _twilioSettings.VerifyServiceSid,
                    phoneNumber,
                    "sms"
                );

                await VerificationResource.CreateAsync(options);

                return "OTP sent successfully.";
            }
            catch (ApiException  ex)
            {
                return Error.Failure("Twilio.SendFailed", ex.Message);
            }
            catch (Exception ex)
            {
                return Error.Failure("OTP.SendError", ex.Message);
            }
        }

        public async Task<ErrorOr<string>> VerifyOtpAsync(Guid userId, string phoneNumber, string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return Error.Validation("OTP.Required", "OTP code is required.");

            try
            {
                var options = new CreateVerificationCheckOptions(
                    _twilioSettings.VerifyServiceSid)
                {
                    To = phoneNumber,
                    Code = code
                };

                var verificationCheck = await VerificationCheckResource.CreateAsync(options);

                if (verificationCheck.Status != "approved")
                    return Error.Validation("OTP.Invalid", "Invalid or expired OTP.");

                var user = await _context.Users.FirstOrDefaultAsync(x => x.User_Id == userId);

                if (user is null)
                    return Error.NotFound("User.NotFound", "User not found.");

                user.Phone_Number = phoneNumber;
                user.IsPhoneVerified = true;
                user.PhoneVerifiedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return "Phone verified successfully.";
            }
            catch (ApiException  ex)
            {
                return Error.Failure("Twilio.VerifyFailed", ex.Message);
            }
            catch (Exception ex)
            {
                return Error.Failure("OTP.VerifyError", ex.Message);
            }
        }
    }
}
