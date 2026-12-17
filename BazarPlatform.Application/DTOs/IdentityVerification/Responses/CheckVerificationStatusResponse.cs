using BazarPlatform.Core.Enums;

namespace BazarPlatform.Application.DTOs.IdentityVerification.Responses;

public class CheckVerificationStatusResponse
{
   public Guid Id { get; set; }
   public  VerificationStatus VerificationStatus { get; set; }
   public string? RejectionReason { get; set; }
}