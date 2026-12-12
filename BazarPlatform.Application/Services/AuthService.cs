using System.IdentityModel.Tokens.Jwt;
using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Auth;
using BazarPlatform.Application.Interfaces.Common;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Entities.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BazarPlatform.Application.Services;

public class AuthService(UserManager<ApplicationUser> userManager,RoleManager<IdentityRole<Guid>> roleManager, IAppDbContext appDbContext, IJwtProvider jwtProvider)
    : IAuthService
{
    private readonly UserManager<ApplicationUser>  _userManager = userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager = roleManager;
    private readonly IAppDbContext _appDbContext = appDbContext;
    private readonly IJwtProvider _jwtProvider = jwtProvider;


    public async Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
       var user = await _userManager.FindByEmailAsync(request.Email);

       if (user is not null)
       {
           return ApiResponse<AuthResponse>.Failure("The Email is exist, Use Another Email");
       }

       user = new ApplicationUser()
       {
           Email = request.Email,
           UserName = request.Email,
           FirstName = request.Firstname,
           LastName = request.Lastname,
           PhoneNumber = request.PhoneNumber,
       }; 
       
       var  result = await _userManager.CreateAsync(user, request.Password);
       if (!result.Succeeded)
       {
           return ApiResponse<AuthResponse>.Failure(result.Errors.First().Description);
       }

       if (await _roleManager.RoleExistsAsync(AspRoles.Member))
         await _userManager.AddToRoleAsync(user, AspRoles.Member);
       
       var authResponse = await CreateTokensForUser(user);
       return ApiResponse<AuthResponse>.Success(authResponse, "Registration successfully");
    }

    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            return ApiResponse<AuthResponse>.Failure("Email Or Password Is Wrong");
        }
        var authResponse =  await CreateTokensForUser(user);
        return ApiResponse<AuthResponse>.Success(authResponse, "Login successfully");
    }

    public async Task<ApiResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest refreshToken, CancellationToken cancellationToken = default)
    {
       var token = await _appDbContext.RefreshTokens.Include(x => x.User).FirstOrDefaultAsync(x => x.Token == refreshToken.RefreshToken, cancellationToken: cancellationToken);

       if (token == null)
       {
           return ApiResponse<AuthResponse>.Failure("Refresh Token Is Wrong");
       }

       if (token.IsRevoked)
       {
          await RevokeAllTokens(token.UserId);
          return ApiResponse<AuthResponse>.Failure("An unauthorized login attempt has been detected. Please log in again.");
       }

       if (token.IsExpired)
       {
           return ApiResponse<AuthResponse>.Failure("Refresh Token Is Expired");
       }
       
       token.Revoked =  DateTime.UtcNow;
       var authResponse = await CreateTokensForUser(token.User, false);
       token.ReplacedByToken =  authResponse.RefreshToken;
       var res = await _appDbContext.SaveChangesAsync(cancellationToken);

       if (res > 0)
       {
           return ApiResponse<AuthResponse>.Success(authResponse, "Token has been Refreshed successfully");
       }
       else
       {
           return ApiResponse<AuthResponse>.Failure("Cannot Refresh Token");
       }
    }

    public async Task<ApiResponse<bool>> RevokeTokenAsync(LogoutRequest refreshToken, CancellationToken cancellationToken = default)
    {
        var token = await _appDbContext.RefreshTokens.Include(x => x.User).FirstOrDefaultAsync(x => x.Token == refreshToken.RefreshToken, cancellationToken: cancellationToken);

        if (token == null)
        {
            return ApiResponse<bool>.Failure("Refresh Token Is Wrong");
        }

        if (token.IsRevoked)
        {
            await RevokeAllTokens(token.UserId);
            return ApiResponse<bool>.Failure("An unauthorized login attempt has been detected. Please log in again.");
        }

        if (token.IsExpired)
        {
            return ApiResponse<bool>.Failure("Refresh Token Is Expired");
        }
        
        token.Revoked =  DateTime.UtcNow;
        var res =  await _appDbContext.SaveChangesAsync(cancellationToken);

        if (res > 0) 
        {
           return ApiResponse<bool>.Success(true,  "Refresh Token has been revoked successfully");
        }
        else
        {
            return ApiResponse<bool>.Failure("Cannot Revoke Refresh Token");
        }
    }
    
    
    // Helpers

    private async Task RevokeAllTokens(Guid userId)
    {
        var tokens =  await _appDbContext.RefreshTokens.Where(x => x.UserId == userId && x.Revoked == null && x.Expires > DateTime.UtcNow ).ToListAsync();

        foreach (var token in tokens)
        {
            token.ReasonRevoked = "UnAuthorized Attempt";
            token.Revoked = DateTime.UtcNow;
        }

        await _appDbContext.SaveChangesAsync();
    }
    
    private async Task<AuthResponse> CreateTokensForUser(ApplicationUser user, bool saveChanges = true)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var accessToken =  _jwtProvider.GenerateAccessToken(user , roles);
        var refreshToken = _jwtProvider.GenerateRefreshToken();
        
        refreshToken.UserId = user.Id;
        _appDbContext.RefreshTokens.Add(refreshToken);

        if (saveChanges)
        {
            await _appDbContext.SaveChangesAsync();
        }

        return new AuthResponse
        {
            IsAuthenticated =  true,
            Roles =  roles,
            Email =  user.Email ?? string.Empty,
            Token = new JwtSecurityTokenHandler().WriteToken(accessToken),
            ExpiresOn = accessToken.ValidTo,
            RefreshToken = refreshToken.Token,
            RefreshTokenExpiresOn = refreshToken.Expires,
        };
    }
}