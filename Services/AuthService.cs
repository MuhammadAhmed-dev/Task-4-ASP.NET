using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

public class AuthService : IAuthService
{
    private readonly IConfiguration _config;

    public AuthService(IConfiguration config)
    {
        _config = config;
    }

    public string? Authenticate(string username, string password)
    {
        // 1. Check credentials directly against appsettings.json
        if (username != _config["TestUser:Username"] || 
            password != _config["TestUser:Password"])
        {
            return null; // or throw a custom exception depending on your architecture
        }

        // 2. Setup token signing keys
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // 3. Attach user identity info
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // 4. Create the JWT
        var token = new JwtSecurityToken(
            issuer:             _config["jwt:Issuer"],
            audience:           _config["jwt:Audience"],
            claims:             claims,
            expires:            DateTime.UtcNow.AddHours(2),
            signingCredentials: credentials
        );

        // 5. Return the serialized token string
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}