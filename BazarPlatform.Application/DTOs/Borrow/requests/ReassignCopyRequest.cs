using BazarPlatform.Core.Enums;

namespace BazarPlatform.Application.DTOs.Borrow.requests;

public class ReassignCopyRequest
{
    public string NotesForBorrow { get; set; } =  string.Empty;
    public BookCopyStatus OldCopyStatus { get; set; }

}