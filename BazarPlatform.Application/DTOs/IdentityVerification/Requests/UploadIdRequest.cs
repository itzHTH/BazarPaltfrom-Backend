using BazarPlatform.Application.Common.Models;

namespace BazarPlatform.Application.DTOs.IdentityVerification.Requests;

public class UploadIdRequest
{
   public UploadedFile IdFront { get; set; } = null!;
   public UploadedFile IdBack { get; set; } = null!;
}