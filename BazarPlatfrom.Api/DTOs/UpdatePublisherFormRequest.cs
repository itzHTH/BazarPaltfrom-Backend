using System.ComponentModel.DataAnnotations;

namespace BazarPlatfrom.Api.DTOs;

public class UpdatePublisherFormRequest
{
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string? Name { get; set; }
    public IFormFile? ImageFile { get; set; }
}