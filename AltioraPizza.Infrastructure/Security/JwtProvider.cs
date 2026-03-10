using AltioraPizza.Domain.Entities;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace AltioraPizza.Infrastructure.Security;

public class JwtProvider(IConfiguration configuration)
{
    public string Generate(Customer customer)
    {
        var claims = new Claim[]
        {
            new (JwtRegisteredClaimNames.Sub,customer.Id.ToString()),
            new (JwtRegisteredClaimNames.Email, customer.Email ?? throw new InvalidOperationException("Customer email cannot be null")),
            new("name", $"{customer.FirstName} {customer.LastName}")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);

    }
}


