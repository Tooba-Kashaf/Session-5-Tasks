using Microsoft.AspNetCore.Mvc;
using ParkingManagement.Auth;
using ParkingManagement.DTOs;
using ParkingManagement.Exceptions;

namespace ParkingManagement.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtTokenGenerator _tokenGenerator;

        public AuthController(IJwtTokenGenerator tokenGenerator)
        {
            _tokenGenerator = tokenGenerator;
        }

        // POST api/auth/login — hardcoded credentials, returns a JWT on success.
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDto request)
        {
            // Hardcoded check (assignment requirement). In a real app this would
            // verify against a user store with hashed passwords.
            if (request.Username != "admin" || request.Password != "password123")
            {
                throw new InvalidLoginException();
            }

            LoginResponseDto loginResponse = _tokenGenerator.GenerateToken(request.Username);
            return Ok(loginResponse);
        }
    }
}