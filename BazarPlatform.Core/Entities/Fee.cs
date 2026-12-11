using BazarPlatform.Core.Common;
using BazarPlatform.Core.Enums;

namespace BazarPlatform.Core.Entities;

public class Fee : BaseEntity<Guid>
{
    public Guid BorrowId { get; set; }
    public Borrowing Borrowing { get; set; } = null!;

    public Guid? ProcessedByAdminId { get; set; }
    public ApplicationUser? ProcessedByAdmin { get; set; }

    public decimal FeeAmount { get; set; }
    public FeeType FeeType { get; set; }
    public FeeStatus Status { get; set; } = FeeStatus.Unpaid;
    public DateTime? PaidAt { get; set; }
    public short? DaysOverDue { get; set; }
}