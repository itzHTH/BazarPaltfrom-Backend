using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BazarPlatform.Application.Common.Settings;
using BazarPlatform.Application.Interfaces.Common;
using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Entities.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BazarPlatform.Application.Helpers;

public class JwtProvider : IJwtProvider
{
    readonly JwtSettings  _jwtSettings;
    public JwtProvider(IOptions<JwtSettings> jwtSettings)
    {
        _jwtSettings = jwtSettings.Value;
    }


    public JwtSecurityToken GenerateAccessToken(ApplicationUser user, IList<string> roles)
    {
        var userClaim = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
            new Claim("Firstname", user.FirstName),
            new Claim("Lastname", user.LastName)
        };

        var roleClaims = new List<Claim>();
        foreach (var role in roles)
        {
            roleClaims.Add(new Claim(ClaimTypes.Role, role));
        }

        
        
       var claim = userClaim.Union(roleClaims);
        
        var symmetricKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var signingCredentials = new SigningCredentials(symmetricKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
           issuer: _jwtSettings.Issuer,
           audience: _jwtSettings.Audience,
           claims: claim,
           expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
           signingCredentials: signingCredentials);

        return token;
    }

    public RefreshToken GenerateRefreshToken()
    {
        var rndmBytes = new Byte[32];
        using var rndmGenerator = RandomNumberGenerator.Create();
        rndmGenerator.GetBytes(rndmBytes);

        return new RefreshToken
        {
            Token = Convert.ToBase64String(rndmBytes),
            Expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            Created = DateTime.UtcNow,

        };
            
    }
}