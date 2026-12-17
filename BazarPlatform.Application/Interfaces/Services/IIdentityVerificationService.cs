using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.IdentityVerification;
using BazarPlatform.Application.DTOs.IdentityVerification.Requests;
using BazarPlatform.Application.DTOs.IdentityVerification.Responses;

namespace BazarPlatform.Application.Interfaces.Services;

public interface IIdentityVerificationService
{
    // User
    Task<ApiResponse<bool>> UploadUserIdCards(UploadIdRequest uploadIdRequest, CancellationToken cancellationToken = default);
    Task<ApiResponse<CheckVerificationStatusResponse>> CheckUserVerificationStatus(CancellationToken cancellationToken = default);
    
    // Admin (Librarian)
    Task<ApiResponse<bool>> UpdateUserVerificationStatusByAdmin(UpdateUserVerifyRequest updateUserVerifyRequest,  CancellationToken cancellationToken = default);
    Task<ApiResponse<List<IdentityVerificationDto>>> GetAllUserVerifications(CancellationToken cancellationToken = default);
    
}