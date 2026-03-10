// AltioraPizza.Application/Common/Models/ErrorResponse.cs
namespace AltioraPizza.Application.Common.Models;

public record ErrorResponse(
    int StatusCode,
    string Message,
    string? Details = null);