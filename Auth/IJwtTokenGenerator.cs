using ParkingManagement.DTOs;

namespace ParkingManagement.Auth
{
    public interface IJwtTokenGenerator
    {
        // Builds a signed JWT for the given user and returns it with its expiry.
        LoginResponseDto GenerateToken(string username);
    }
}