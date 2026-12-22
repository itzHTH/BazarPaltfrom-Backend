namespace BazarPlatform.Application.DTOs.Book.Requests;

public class GetAllBooksWithFiltersRequest
{
    public Guid? CategoryId { get; set; }
    
    public Guid? PublisherId { get; set; }
    
}