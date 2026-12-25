using BazarPlatform.Application.Common.Models;
using BazarPlatform.Application.DTOs.Publisher.Requests;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities.Constants;
using BazarPlatfrom.Api.Authorization.Policies;
using BazarPlatfrom.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BazarPlatfrom.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/publishers")]
public class PublisherController(IPublisherService publisherService) : ControllerBase
{
    private readonly IPublisherService _publisherService = publisherService;
    
    [HttpGet]
    [Authorize(Roles = $"{AspRoles.Librarian},{AspRoles.Member}", Policy = AuthorizationPolicies.VerifiedActiveMember)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllPublishers( CancellationToken cancellationToken)
    {
        var response = await _publisherService.GetAllPublishers(cancellationToken);
        
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{AspRoles.Librarian},{AspRoles.Member}", Policy = AuthorizationPolicies.VerifiedActiveMember)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPublisher(Guid id, CancellationToken cancellationToken)
    {
        var response = await _publisherService.GetPublisherById(id, cancellationToken);
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpPost]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePublisher([FromBody] CreatePublisherRequest request, CancellationToken cancellationToken)
    {
        var response = await _publisherService.CreatePublisher(request, cancellationToken);
        return response.Succeeded ? CreatedAtAction(
                nameof(GetPublisher),
                    new { id = response.Data!.Id },
                    response) : BadRequest(response);
    }

    [HttpPatch("{id:guid}")]
    [Authorize(Roles = AspRoles.Librarian)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdatePublisher(Guid id, [FromForm] UpdatePublisherFormRequest request, CancellationToken cancellationToken)
    {
            await using var imgFileStream = request.ImageFile?.OpenReadStream();

             var updateRequest = new UpdatePublisherRequest
            {
                Name = request.Name,
                ProfilePicture = imgFileStream is not null ? new UploadedFile
                {
                    ContentType =  request.ImageFile!.ContentType,
                    Content = imgFileStream,
                    FileName = request.ImageFile.FileName,
                    Length =  imgFileStream.Length,
                } :  null,
            };
     
             var  response = await _publisherService.UpdatePublisher(id, updateRequest, cancellationToken);
             return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeletePublisher(Guid id, CancellationToken cancellationToken)
    { 
        var response = await _publisherService.DeletePublisher(id, cancellationToken);
       return response.Succeeded ? NoContent() : BadRequest(response);
    }
}