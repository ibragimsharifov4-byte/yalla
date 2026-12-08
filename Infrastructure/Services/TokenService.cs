using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public class TokenService(IConfiguration configuration)
{
    private readonly IConfiguration _configuration = configuration;

    public string GenerateToken(IdentityUser user , IList<string> Role)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier , user.Id),
            new Claim(ClaimTypes.Name , user.UserName!)
        };

        foreach (var role in Role)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        var dentails = new SigningCredentials(key , SecurityAlgorithms.HmacSha256);

        var jwtToken = new JwtSecurityToken(
            issuer : _configuration["Jwt:Issuer"],
            audience : _configuration["Jwt:Audience"],
            claims : claims,
            expires : DateTime.UtcNow.AddMinutes(double.Parse(_configuration["Jwt:Expires"]!)),
            signingCredentials : dentails
        );

        return new JwtSecurityTokenHandler().WriteToken(jwtToken);
    }

}
