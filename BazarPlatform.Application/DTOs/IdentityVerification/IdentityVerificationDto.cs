using BazarPlatform.Core.Enums;

namespace BazarPlatform.Application.DTOs.IdentityVerification;

public class IdentityVerificationDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public VerificationStatus Status { get; set; } = VerificationStatus.Pending;
    public string? RejectionReason { get; set; }
    public string IdFrontImgUrl { get; set; } = string.Empty;
    public string IdBackImgUrl { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } 
}