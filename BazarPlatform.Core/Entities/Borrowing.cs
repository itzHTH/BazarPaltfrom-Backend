using BazarPlatform.Core.Common;
using BazarPlatform.Core.Enums;

namespace BazarPlatform.Core.Entities;

public class Borrowing : BaseEntity<Guid>
{
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;

    public Guid BookCopyId { get; set; }
    public BookCopy BookCopy { get; set; } = null!;

    public BorrowingStatus Status { get; set; } = BorrowingStatus.Pending;
    public decimal ServiceAmount { get; set; }

    public DateTime? DueDate { get; set; }
    public DateTime? PickupDeadline { get; set; }
    public DateTime? BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? Note { get; set; }

    // Navigation Properties
    public SecurityDeposit? SecurityDeposit { get; set; }
    public ICollection<Fee> Fees { get; set; } = new List<Fee>();
}