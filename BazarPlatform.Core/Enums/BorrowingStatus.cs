namespace BazarPlatform.Core.Enums;

public enum BorrowingStatus
{
    Pending = 1,
    Preparing = 2,
    ReadyForPickup = 3,
    Borrowed = 4,
    Returned = 5,
    Rejected = 6,
    Cancelled = 7,
    Expired = 8,
    Lost = 9
}