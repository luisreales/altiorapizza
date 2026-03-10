namespace AltioraPizza.Application.DTOs.Auth;

public record AuthResponse(string Token, string FullName, string Email);