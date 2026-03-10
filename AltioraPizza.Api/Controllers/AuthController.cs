// AltioraPizza.Api/Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using AltioraPizza.Application.DTOs.Auth;

namespace AltioraPizza.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // For the demo, you can return a hardcoded token or wire your JwtProvider
        return Ok(new AuthResponse("fake-jwt-token-xyz", "Luis Reales", request.Email));
    }
}