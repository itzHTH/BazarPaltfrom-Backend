using BazarPlatform.Core.Enums;

namespace BazarPlatform.Application.DTOs.IdentityVerification.Requests;

public class UpdateUserVerifyRequest
{
    public Guid VerificationId { get; set; }
    public VerificationStatus VerificationStatus { get; set; }
    public string? RejectionReason  { get; set; }
}