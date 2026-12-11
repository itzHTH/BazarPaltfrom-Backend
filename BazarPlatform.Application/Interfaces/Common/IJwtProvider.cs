using System.IdentityModel.Tokens.Jwt;
using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Entities.Auth;

namespace BazarPlatform.Application.Interfaces.Common;

public interface IJwtProvider
{
    JwtSecurityToken GenerateAccessToken(ApplicationUser user, IList<string> roles);
    RefreshToken GenerateRefreshToken();
}