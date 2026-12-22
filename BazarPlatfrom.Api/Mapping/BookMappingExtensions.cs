using BazarPlatform.Application.Common;
using BazarPlatform.Application.Common.Models;
using BazarPlatform.Application.DTOs.Book.Requests;
using BazarPlatfrom.Api.DTOs;

namespace BazarPlatfrom.Api.Mapping;

public static class BookMappingExtensions
{
    public static UpdateBookRequest ToUpdateBookRequest(
        this UpdateBookFormRequest request,
        IFormCollection form,
        Stream? imageStream)
    {
        bool IsSent(string propertyName)
        {
            return form.Keys.Any(key =>
                key.Equals(propertyName, StringComparison.OrdinalIgnoreCase) ||
                key.StartsWith($"{propertyName}[", StringComparison.OrdinalIgnoreCase));
        }

        return new UpdateBookRequest
        {
            Title = new Optional<string?>(
                IsSent(nameof(request.Title)),
                request.Title),

            Description = new Optional<string?>(
                IsSent(nameof(request.Description)),
                request.Description),

            Isbn = new Optional<string?>(
                IsSent(nameof(request.Isbn)),
                request.Isbn),

            PublishYear = new Optional<short?>(
                IsSent(nameof(request.PublishYear)),
                request.PublishYear),

            Price = new Optional<decimal?>(
                IsSent(nameof(request.Price)),
                request.Price),
            
            CanBorrow = new Optional<bool?>(IsSent(nameof(request.CanBorrow))
                ,request.CanBorrow),

            CategoryId = new Optional<Guid?>(
                IsSent(nameof(request.CategoryId)),
                request.CategoryId),

            PublisherId = new Optional<Guid?>(
                IsSent(nameof(request.PublisherId)),
                request.PublisherId),
            
            AuthorId = request.ClearAuthors
                ? new Optional<List<Guid>?>(true, [])
                : new Optional<List<Guid>?>(
                    IsSent(nameof(request.AuthorId)),
                    request.AuthorId),

            CoverImgFile = imageStream is not null
                ? new Optional<UploadedFile?>(
                    true,
                    new UploadedFile
                    {
                        ContentType = request.CoverImgFile!.ContentType,
                        Content = imageStream,
                        FileName = request.CoverImgFile.FileName,
                        Length = request.CoverImgFile.Length
                    })
                : default
        };
    }
}
