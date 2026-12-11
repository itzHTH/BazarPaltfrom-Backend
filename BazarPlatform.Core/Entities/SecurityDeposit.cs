using BazarPlatform.Core.Common;
using BazarPlatform.Core.Enums;

namespace BazarPlatform.Core.Entities;

public class SecurityDeposit : BaseEntity<Guid>
{
    public Guid BorrowId { get; set; }
    public Borrowing Borrowing { get; set; } = null!;

    public Guid? ProcessedByAdminId { get; set; }
    public ApplicationUser? ProcessedByAdmin { get; set; }

    public decimal HeldAmount { get; set; }
    public decimal ForfeitedAmount { get; set; } = 0;
    public SecurityDepositStatus Status { get; set; } = SecurityDepositStatus.Held;
    public DateTime? RefundedAt { get; set; }
    public string? Note { get; set; }
}