namespace ParkingManagement.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; init; }
        public DateTime ExpiresAt { get; init; }
    }
}