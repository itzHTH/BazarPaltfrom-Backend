using BazarPlatform.Application.Common;
using BazarPlatform.Application.Common.Models;
using BazarPlatform.Application.DTOs.IdentityVerification;
using BazarPlatform.Application.DTOs.IdentityVerification.Requests;
using BazarPlatform.Application.DTOs.IdentityVerification.Responses;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities.Constants;
using BazarPlatfrom.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BazarPlatfrom.Api.Controllers;

[ApiController]
[Route("api/v1/identity-verifications")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class IdentityVerificationController(IIdentityVerificationService identityVerificationService) : ControllerBase
{
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(25 * 1024 * 1024)] // 25 MB
    [Authorize(Roles = AspRoles.Member)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadIdForVerification(
        [FromForm] UploadIdFormRequest request,
        CancellationToken cancellationToken)
    {
        if (request.IdFront is null || request.IdBack is null)
            return BadRequest(ApiResponse<bool>.Failure("Front and back ID images are required."));

        await using var frontStream = request.IdFront.OpenReadStream();
        await using var backStream = request.IdBack.OpenReadStream();

        var uploadIdRequest = new UploadIdRequest
        {
            IdFront = new UploadedFile
            {
                ContentType = request.IdFront.ContentType,
                Content = frontStream,
                FileName = request.IdFront.FileName,
                Length = request.IdFront.Length
            },
            IdBack = new UploadedFile
            {
                ContentType = request.IdBack.ContentType,
                Content = backStream,
                FileName = request.IdBack.FileName,
                Length = request.IdBack.Length
            }
        };

        var result = await identityVerificationService
            .UploadUserIdCards(uploadIdRequest, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpGet("status")]
    [Authorize(Roles = AspRoles.Member)]
    [ProducesResponseType(typeof(ApiResponse<CheckVerificationStatusResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CheckVerificationStatusResponse>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CheckVerificationStatus(CancellationToken cancellationToken)
    {
        var result = await identityVerificationService
            .CheckUserVerificationStatus(cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpGet]
    [Authorize(Roles = $"{AspRoles.Admin},{AspRoles.Librarian}")]
    [ProducesResponseType(typeof(ApiResponse<List<IdentityVerificationDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<List<IdentityVerificationDto>>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllVerifications(CancellationToken cancellationToken)
    {
        var result = await identityVerificationService
            .GetAllUserVerifications(cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("status")]
    [Authorize(Roles = $"{AspRoles.Admin},{AspRoles.Librarian}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateVerificationStatus(
        [FromBody] UpdateUserVerifyRequest request,
        CancellationToken cancellationToken)
    {
        var result = await identityVerificationService
            .UpdateUserVerificationStatusByAdmin(request, cancellationToken);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }
}