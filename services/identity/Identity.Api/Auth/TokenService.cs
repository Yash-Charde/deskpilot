using System.Security.Claims;
using System.Text;
using Identity.Api.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Identity.Api.Auth;

public class TokenService(IOptions<JwtOptions> options)
{
    public LoginResponse CreateLogin(User user)
    {
        var jwt = options.Value;
        var expiresAt = DateTime.UtcNow.AddMinutes(jwt.ExpiryMinutes);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            Expires = expiresAt,

            Subject = new ClaimsIdentity([
                new Claim("sub", user.Id.ToString()),
                new Claim("name", user.FullName),
                new Claim("role", user.Role.ToString())
            ]),

            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                SecurityAlgorithms.HmacSha256
            )
        });

        return new LoginResponse(token, expiresAt, new UserResponse(user.Id, user.Email, user.FullName, user.Role));
    }
}