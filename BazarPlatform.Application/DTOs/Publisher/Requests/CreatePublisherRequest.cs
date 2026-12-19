using BazarPlatform.Application.Common.Models;

namespace BazarPlatform.Application.DTOs.Publisher.Requests;

public class CreatePublisherRequest
{
    public string Name { get; set; } = string.Empty;
}