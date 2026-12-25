using BazarPlatform.Core.Enums;

namespace BazarPlatform.Application.DTOs.Borrow.requests;

public class RejectBorrowRequest
{
    public string Notes { get; set; } =  string.Empty;
    public BookCopyStatus? NewCopyStatus { get; set; }
    
}