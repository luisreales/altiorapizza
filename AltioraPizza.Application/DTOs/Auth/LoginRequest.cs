//For your login screen, we need simple structures to handle credentials and tokens.
namespace AltioraPizza.Application.DTOs.Auth;

public record LoginRequest(string Email, string Password);