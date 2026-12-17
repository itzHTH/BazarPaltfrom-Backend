namespace BazarPlatform.Application.Interfaces.Common;

public interface ICurrentUser
{
    Guid? UserId { get; }         
    string? Email { get; }
    string? Role { get; }
}