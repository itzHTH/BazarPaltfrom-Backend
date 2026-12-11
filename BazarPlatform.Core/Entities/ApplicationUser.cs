using BazarPlatform.Core.Entities.Auth;
using BazarPlatform.Core.Enums;
using Microsoft.AspNetCore.Identity;

namespace BazarPlatform.Core.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsVerified { get; set; } = false;
    public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;
    
    // Audit & Soft Delete
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }

    // Navigation Properties
    public ICollection<IdentityVerification> Verifications { get; set; } = new List<IdentityVerification>();
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    
    // For Admin 
    public ICollection<IdentityVerification> ReviewedVerifications { get; set; } = new List<IdentityVerification>();
    public ICollection<SecurityDeposit> ProcessedDeposits { get; set; } = new List<SecurityDeposit>();
    public ICollection<Fee> ProcessedFees { get; set; } = new List<Fee>();
}