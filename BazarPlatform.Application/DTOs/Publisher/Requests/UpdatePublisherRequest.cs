using BazarPlatform.Application.Common.Models;

namespace BazarPlatform.Application.DTOs.Publisher.Requests;

public class UpdatePublisherRequest
{
    public string? Name { get; set; } = String.Empty;
    public UploadedFile? ProfilePicture { get; set; } = null;
}