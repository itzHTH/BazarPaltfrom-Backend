using BazarPlatform.Application.DTOs.Borrow.requests;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities.Constants;
using BazarPlatfrom.Api.Authorization.Policies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BazarPlatfrom.Api.Controllers;

[ApiController]
[Route("api/v1/borrowings")]
[Authorize]
public class BorrowController(IBorrowService borrowService) : ControllerBase
{
    private readonly IBorrowService _borrowService = borrowService;

    [HttpPost("{id:guid}")]
    [Authorize(Roles = $"{AspRoles.Member}", Policy = AuthorizationPolicies.VerifiedActiveMember)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestBorrow(Guid id, CancellationToken cancellationToken)
    {
        var res = await _borrowService.ReserveBook(id, cancellationToken);
        return res.Succeeded ? Ok(res) : BadRequest(res); // TODO: Convert To CreatedAtAction When Implement GetEndpoint
    }
    
    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = $"{AspRoles.Member}", Policy = AuthorizationPolicies.VerifiedActiveMember)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CancelBorrow(Guid id, CancellationToken cancellationToken)
    {
        var res = await _borrowService.CancelBorrow(id, cancellationToken);
        return res.Succeeded ? Ok(res) : BadRequest(res);
    }
    
    [HttpPost("{id:guid}/reject")]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RejectBorrow(Guid id, RejectBorrowRequest request , CancellationToken cancellationToken)
    {
        var res = await _borrowService.RejectBorrow(id, request, cancellationToken);
        return res.Succeeded ? Ok(res) : BadRequest(res);
    }

    
    
}