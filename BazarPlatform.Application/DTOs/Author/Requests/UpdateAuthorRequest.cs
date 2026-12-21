using BazarPlatform.Application.Common;
using BazarPlatform.Application.Common.Models;

namespace BazarPlatform.Application.DTOs.Author.Requests;

public class UpdateAuthorRequest
{
    public Optional<string?> FirstName { get; set; }

    public Optional<string?> LastName { get; set; }

    public Optional<string?> Bio { get; set; }

    public Optional<Guid?> SpecialtyId { get; set; }
}