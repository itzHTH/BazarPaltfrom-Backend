using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Auth;

namespace BazarPlatform.Application.Interfaces.Services;

public interface IAuthService
{
    Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request,  CancellationToken cancellationToken = default);
    Task<ApiResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest refreshToken,  CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> RevokeTokenAsync(LogoutRequest refreshToken,   CancellationToken cancellationToken = default);
}