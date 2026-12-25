using BazarPlatform.Application.DTOs.Book.Requests;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities.Constants;
using BazarPlatfrom.Api.Authorization.Policies;
using BazarPlatfrom.Api.DTOs;
using BazarPlatfrom.Api.Mapping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BazarPlatfrom.Api.Controllers;
[ApiController]
[Route("api/v1/books")]
[Authorize]
public class BookController(IBookService bookService) : ControllerBase
{
    private readonly IBookService _bookService = bookService;
  
    [HttpGet]
    [Authorize(Roles = $"{AspRoles.Librarian},{AspRoles.Member}", Policy = AuthorizationPolicies.VerifiedActiveMember)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllBooks([FromQuery] GetAllBooksWithFiltersRequest request, CancellationToken cancellationToken)
    {
        var response = await _bookService.GetAllBooksWithFilter(request, cancellationToken);
        
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{AspRoles.Librarian},{AspRoles.Member}", Policy = AuthorizationPolicies.VerifiedActiveMember)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetBook(Guid id, CancellationToken cancellationToken)
    {
        var response = await _bookService.GetBookById(id, cancellationToken);
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpPost]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateBook([FromBody] CreateBookRequest request, CancellationToken cancellationToken)
    {
        var response = await _bookService.CreateBook(request, cancellationToken);
        return response.Succeeded ? CreatedAtAction(
                nameof(GetBook),
                    new { id = response.Data!.Id },
                    response) : BadRequest(response);
    }
    
    [HttpGet("{id:guid}/copies")]
    [Authorize(Roles = $"{AspRoles.Librarian},{AspRoles.Member}", Policy = AuthorizationPolicies.VerifiedActiveMember)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllBookCopies(Guid id, CancellationToken cancellationToken)
    {
        var response = await _bookService.GetAllBookCopies(id, cancellationToken);
        
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpGet("copy/{id:guid}")]
    [Authorize(Roles = $"{AspRoles.Librarian},{AspRoles.Member}", Policy = AuthorizationPolicies.VerifiedActiveMember)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetBookCopy(Guid id, CancellationToken cancellationToken)
    {
        var response = await _bookService.GetBookCopyById(id, cancellationToken);
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpPost("{id:guid}/copy")]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateBookCopy(Guid id ,[FromBody] CreateBookCopyRequest request, CancellationToken cancellationToken)
    {
        var response = await _bookService.CreateBookCopy(id, request, cancellationToken);
        return response.Succeeded ? CreatedAtAction(
            nameof(GetBookCopy),
            new { id = response.Data!.Id },
            response) : BadRequest(response);
    }

    [HttpPatch("{id:guid}")]
    [Authorize(Roles = AspRoles.Librarian)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateBook(Guid id, [FromForm] UpdateBookFormRequest request,
        CancellationToken cancellationToken)
    {
        // Read submitted form fields
        var form = await Request.ReadFormAsync(cancellationToken);

        // Open image stream
        await using var imageStream =
            request.CoverImgFile?.OpenReadStream();

        // Map Form DTO to Application DTO
        var updateRequest = request.ToUpdateBookRequest(
            form,
            imageStream);

        // Call Service
        var response = await _bookService.UpdateBook(
            id,
            updateRequest,
            cancellationToken);

        return response.Succeeded
            ? Ok(response)
            : BadRequest(response);
    }


    [HttpPatch("copy/{id:guid}")]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateBookCopy(Guid id ,[FromBody] UpdateBookCopyRequest request, CancellationToken cancellationToken)
    {
        var response = await _bookService.UpdateBookCopy(id, request, cancellationToken);
        return response.Succeeded ? Ok(response) : BadRequest(response);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteBook(Guid id, CancellationToken cancellationToken)
    { 
        var response = await _bookService.DeleteBook(id, cancellationToken);
       return response.Succeeded ? NoContent() : BadRequest(response);
    }
    
    [HttpDelete("copy/{id:guid}")]
    [Authorize(Roles = AspRoles.Librarian)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteBookCopy(Guid id, CancellationToken cancellationToken)
    { 
        var response = await _bookService.DeleteBookCopy(id, cancellationToken);
        return response.Succeeded ? NoContent() : BadRequest(response);
    }
}
