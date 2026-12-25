using BazarPlatform.Application.DTOs.Author.Requests;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities.Constants;
using BazarPlatfrom.Api.Authorization.Policies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BazarPlatfrom.Api.Controllers;

[ApiController]
[Route("api/v1/authors")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class AuthorController(IAuthorService authorService) : ControllerBase
{
 private readonly IAuthorService _authorService = authorService;
 
    [HttpGet]
    [Authorize(Roles = $"{AspRoles.Librarian},{AspRoles.Member}", Policy = AuthorizationPolicies.VerifiedActiveMember)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllCategories(CancellationToken cancellationToken)
    {
        var response = await _authorService.GetAllAuthors(cancellationToken);
        
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{AspRoles.Librarian},{AspRoles.Member}", Policy = AuthorizationPolicies.VerifiedActiveMember)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAuthor(Guid id, CancellationToken cancellationToken)
    {
        var response = await _authorService.GetAuthorById(id, cancellationToken);
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpPost]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAuthor([FromBody] CreateAuthorRequest request, CancellationToken cancellationToken)
    {
        var response = await _authorService.CreateAuthor(request, cancellationToken);
        return response.Succeeded ? CreatedAtAction(
                nameof(GetAuthor),
                    new { id = response.Data!.Id },
                    response) : BadRequest(response);
    }

    [HttpPatch("{id:guid}")]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateAuthor(Guid id, [FromBody] UpdateAuthorRequest request, CancellationToken cancellationToken)
    {
        var response = await _authorService.UpdateAuthor(id, request, cancellationToken);
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteAuthor(Guid id, CancellationToken cancellationToken)
    { 
        var response = await _authorService.DeleteAuthor(id, cancellationToken);
       return response.Succeeded ? NoContent() : BadRequest(response);
    }
    
}