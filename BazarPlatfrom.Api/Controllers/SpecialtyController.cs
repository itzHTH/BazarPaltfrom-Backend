using BazarPlatform.Application.DTOs.Specialty.Requests;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities.Constants;
using BazarPlatfrom.Api.Authorization.Policies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BazarPlatfrom.Api.Controllers;


[Route("api/v1/specialties")]
[ApiController]
[Authorize]
public class SpecialtyController(ISpecialtyService specialtyService) : ControllerBase
{
    private readonly ISpecialtyService _specialtyService = specialtyService;
    
    [HttpGet]
    [Authorize(Roles = $"{AspRoles.Librarian},{AspRoles.Member}", Policy = AuthorizationPolicies.VerifiedActiveMember)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllSpecialties(CancellationToken cancellationToken)
    {
        var response = await _specialtyService.GetAllSpecialties(cancellationToken);
        
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{AspRoles.Librarian},{AspRoles.Member}", Policy = AuthorizationPolicies.VerifiedActiveMember)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetSpecialty(Guid id, CancellationToken cancellationToken)
    {
        var response = await _specialtyService.GetSpecialtyById(id, cancellationToken);
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpPost]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateSpecialty([FromBody] CreateSpecialtyRequest request, CancellationToken cancellationToken)
    {
        var response = await _specialtyService.CreateSpecialty(request, cancellationToken);
        return response.Succeeded ? CreatedAtAction(
                nameof(GetSpecialty),
                    new { id = response.Data!.Id },
                    response) : BadRequest(response);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] UpdateSpecialtyRequest request, CancellationToken cancellationToken)
    {
        var response = await _specialtyService.UpdateSpecialty(id, request, cancellationToken);
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken cancellationToken)
    { 
        var response = await _specialtyService.DeleteSpecialty(id, cancellationToken);
       return response.Succeeded ? NoContent() : BadRequest(response);
    }
}