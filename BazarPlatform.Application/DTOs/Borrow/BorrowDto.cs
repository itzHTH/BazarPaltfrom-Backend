using BazarPlatform.Core.Enums;

namespace BazarPlatform.Application.DTOs.Borrow;

public class BorrowDto
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public Guid BookCopyId { get; set; }
    public BorrowingStatus Status { get; set; }
    public decimal ServiceAmount { get; set; }
}