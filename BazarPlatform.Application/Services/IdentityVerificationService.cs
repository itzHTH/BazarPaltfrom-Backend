using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.IdentityVerification;
using BazarPlatform.Application.DTOs.IdentityVerification.Requests;
using BazarPlatform.Application.DTOs.IdentityVerification.Responses;
using BazarPlatform.Application.Interfaces.Common;
using BazarPlatform.Application.Interfaces.Infrastructure;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BazarPlatform.Application.Services;

public class IdentityVerificationService(ICurrentUser currentUser, IFileService fileService, IAppDbContext appDbContext, ILogger<IdentityVerificationService> logger, UserManager<ApplicationUser> userManager)
    : IIdentityVerificationService
{
    
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly IFileService _fileService = fileService;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IAppDbContext _appDbContext = appDbContext;
    private readonly ILogger<IdentityVerificationService> _logger = logger;


    public async Task<ApiResponse<bool>> UploadUserIdCards(UploadIdRequest uploadIdRequest, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        if (userId == Guid.Empty || userId is null) 
            return ApiResponse<bool>.Failure("The User is Not Found");

        var hasActiveRequest = await _appDbContext.IdentityVerifications
            .AnyAsync(
                x => x.UserId == userId
                  && (x.Status == VerificationStatus.Approved || x.Status == VerificationStatus.Pending),
                cancellationToken);

        if (hasActiveRequest)
            return ApiResponse<bool>.Failure("You already have a pending or approved verification.");

        string? frontIdImgUrl = null;
        string? backIdImgUrl = null;

        try
        {
            frontIdImgUrl = await _fileService.SaveAsync(uploadIdRequest.IdFront, "Id-Cards", cancellationToken);
            backIdImgUrl = await _fileService.SaveAsync(uploadIdRequest.IdBack, "Id-Cards", cancellationToken);

            var identity = new IdentityVerification
            {
                UserId = userId.Value,
                Status = VerificationStatus.Pending,
                RejectionReason = null,
                SubmittedAt = DateTime.UtcNow,
                IdFrontImgUrl = frontIdImgUrl,
                IdBackImgUrl = backIdImgUrl,
            };

            _appDbContext.IdentityVerifications.Add(identity);
            var res = await _appDbContext.SaveChangesAsync(cancellationToken);

            if (res <= 0)
            {
                await DeleteSavedImagesAsync(frontIdImgUrl, backIdImgUrl);
                return ApiResponse<bool>.Failure("There's been an error, try again.");
            }

            return ApiResponse<bool>.Success(true, "ID cards submitted successfully and are pending review.");
        }
        catch (ArgumentException ex)
        {
            await DeleteSavedImagesAsync(frontIdImgUrl, backIdImgUrl);
            return ApiResponse<bool>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            await DeleteSavedImagesAsync(frontIdImgUrl, backIdImgUrl);
            _logger.LogError(ex, "Failed to upload ID cards for user {UserId}", userId);
            return ApiResponse<bool>.Failure("The images could not be saved, try again.");
        }
    }

    public async Task<ApiResponse<CheckVerificationStatusResponse>> CheckUserVerificationStatus(CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        if (userId is null || userId == Guid.Empty)
            return ApiResponse<CheckVerificationStatusResponse>.Failure("The User is Not Found");

        var lastVerification = await _appDbContext.IdentityVerifications
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.SubmittedAt)
            .Select(x => new CheckVerificationStatusResponse
            {
                Id = x.Id,
                VerificationStatus = x.Status,
                RejectionReason = x.RejectionReason,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (lastVerification is null)
            return ApiResponse<CheckVerificationStatusResponse>.Failure("You have not sent any verification yet!");

        return ApiResponse<CheckVerificationStatusResponse>.Success(lastVerification);

    }

    public async Task<ApiResponse<bool>> UpdateUserVerificationStatusByAdmin(UpdateUserVerifyRequest updateUserVerifyRequest,
        CancellationToken cancellationToken = default)
    {
      // 1. Validate requested status
    if (updateUserVerifyRequest.VerificationStatus != VerificationStatus.Approved &&
        updateUserVerifyRequest.VerificationStatus != VerificationStatus.Rejected)
    {
        return ApiResponse<bool>.Failure(
            "Only Approved or Rejected statuses are allowed.");
    }

    // 2. Find verification request
    var verification = await _appDbContext.IdentityVerifications
        .FirstOrDefaultAsync(
            x => x.Id == updateUserVerifyRequest.VerificationId,
            cancellationToken);

    if (verification is null)
    {
        return ApiResponse<bool>.Failure(
            "The Verification is Not Found");
    }

    // 3. Only pending requests can be reviewed
    if (verification.Status != VerificationStatus.Pending)
    {
        return ApiResponse<bool>.Failure(
            "Only pending verification requests can be reviewed.");
    }

    // 4. Validate rejection reason
    if (updateUserVerifyRequest.VerificationStatus == VerificationStatus.Rejected &&
        string.IsNullOrWhiteSpace(updateUserVerifyRequest.RejectionReason))
    {
        return ApiResponse<bool>.Failure(
            "Rejection reason is required.");
    }

    // 5. Find the user
    var user = await _userManager.FindByIdAsync(verification.UserId.ToString());

    if (user is null)
    {
        return ApiResponse<bool>.Failure(
            "The User is Not Found");
    }

    // 6. Update verification request
    verification.Status = updateUserVerifyRequest.VerificationStatus;

    verification.RejectionReason =
        updateUserVerifyRequest.VerificationStatus == VerificationStatus.Rejected
            ? updateUserVerifyRequest.RejectionReason!.Trim()
            : null;

    verification.ReviewedAt = DateTime.UtcNow;
    verification.ReviewedByAdminId = _currentUser.UserId;

    // 7. Update user verification state
    user.IsVerified =
        updateUserVerifyRequest.VerificationStatus == VerificationStatus.Approved;

    // 8. Save Both changes (user & verifications)
    var result = await _appDbContext.SaveChangesAsync(cancellationToken);

    return result > 0
        ? ApiResponse<bool>.Success(true)
        : ApiResponse<bool>.Failure(
            "The Verification has not been updated.");
    }

    public async Task<ApiResponse<List<IdentityVerificationDto>>> GetAllUserVerifications(CancellationToken cancellationToken = default)
    {
        var allVerifications = await _appDbContext.IdentityVerifications.AsNoTracking().Select(v => new IdentityVerificationDto
            {
                Id = v.Id,
                UserId = v.UserId,
                Status = v.Status,
                RejectionReason = v.RejectionReason,
                SubmittedAt = v.SubmittedAt,
                IdBackImgUrl = v.IdBackImgUrl,
                IdFrontImgUrl = v.IdFrontImgUrl,
            }).OrderByDescending(v => v.SubmittedAt).ToListAsync(cancellationToken);
        

        return ApiResponse<List<IdentityVerificationDto>>.Success(allVerifications);
    }
    
    private async Task DeleteSavedImagesAsync(string? frontUrl, string? backUrl)
    {
        if (!string.IsNullOrEmpty(frontUrl)) await _fileService.DeleteAsync(frontUrl);
        if (!string.IsNullOrEmpty(backUrl)) await _fileService.DeleteAsync(backUrl);
    }
}