using BazarPlatform.Core.Common;
using BazarPlatform.Core.Enums;

namespace BazarPlatform.Core.Entities;

public class IdentityVerification : BaseEntity<Guid>
{
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;

    public VerificationStatus Status { get; set; } = VerificationStatus.Pending;
    public string? RejectionReason { get; set; }
    public string IdFrontImgUrl { get; set; } = string.Empty;
    public string IdBackImgUrl { get; set; } = string.Empty;
    
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }

    public Guid? ReviewedByAdminId { get; set; }
    public ApplicationUser? ReviewedByAdmin { get; set; }
}