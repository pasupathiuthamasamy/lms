namespace LoanManagementSystem.Core.DTOs.User
{
    public class UpdateProfileImageDto
    {
        public Guid UserId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public byte[] FileBytes { get; set; } = Array.Empty<byte>();
    }
}
