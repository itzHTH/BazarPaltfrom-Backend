using BazarPlatform.Application.Common;
using BazarPlatform.Application.Common.Models;

namespace BazarPlatform.Application.DTOs.Book.Requests;

public class UpdateBookRequest
{
    public Optional<string?> Title { get; set; }
    public Optional<string?> Description { get; set; }
    public Optional<string?> Isbn { get; set; }
    public Optional<short?> PublishYear { get; set; }
    public Optional<bool?> CanBorrow { get; set; }
    public Optional<UploadedFile?> CoverImgFile { get; set; }
    public Optional<decimal?> Price { get; set; }
    
    public Optional<List<Guid>?> AuthorId { get; set; }
    public Optional<Guid?> CategoryId { get; set; }
    public Optional<Guid?> PublisherId { get; set; }
}