using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Publisher;
using BazarPlatform.Application.DTOs.Publisher.Requests;
using BazarPlatform.Application.Interfaces.Common;
using BazarPlatform.Application.Interfaces.Infrastructure;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BazarPlatform.Application.Services;

public class PublisherService(IAppDbContext appDbContext, IFileService fileService, ILogger<PublisherService> logger) : IPublisherService
{
    
    private readonly IAppDbContext _appDbContext = appDbContext;
    private readonly IFileService _fileService = fileService;
    private readonly ILogger<PublisherService> _logger = logger;

    public async Task<ApiResponse<List<PublisherDto>>> GetAllPublishers(CancellationToken cancellationToken = default)
    {
        var  publisher = await _appDbContext.Publishers.AsNoTracking().Select(p => new PublisherDto
        {
            Id =  p.Id,
           Name = p.Name,
           ImgUrl =  p.ImgUrl
        } ).ToListAsync(cancellationToken);
       
        return ApiResponse<List<PublisherDto>>.Success(publisher);
    }

    public async Task<ApiResponse<PublisherDto>> GetPublisherById(Guid id, CancellationToken cancellationToken = default)
    {
        var  publisher = await _appDbContext.Publishers.AsNoTracking().Where(c => c.Id == id).Select(publisher => new PublisherDto
        {
            Id = publisher.Id,
            Name = publisher.Name,
            ImgUrl = publisher.ImgUrl
        } ).FirstOrDefaultAsync(cancellationToken);
       
        if (publisher == null)
        {
            return ApiResponse<PublisherDto>.Failure("Publisher not found");
        }
       
        return ApiResponse<PublisherDto>.Success(publisher);
    }

    public async Task<ApiResponse<PublisherDto>> CreatePublisher(CreatePublisherRequest request, CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();
        
        var isCategoryExist = await _appDbContext.Publishers.AnyAsync(publisher => publisher.Name == name, cancellationToken: cancellationToken);

        if (isCategoryExist)
        {
            return ApiResponse<PublisherDto>.Failure("The Publisher already exists");
        }

        var newPublisher = new Publisher
        {
            Name = name
        };
       
        _appDbContext.Publishers.Add(newPublisher);
        await _appDbContext.SaveChangesAsync(cancellationToken);

        var publisherDto = new PublisherDto
        {
            Id = newPublisher.Id,
            Name = newPublisher.Name,
            ImgUrl = newPublisher.ImgUrl
        };

        return ApiResponse<PublisherDto>.Success(publisherDto);
    }

    public async Task<ApiResponse<bool>> UpdatePublisher(Guid id, UpdatePublisherRequest request, CancellationToken cancellationToken = default)
    {
        var publisher = await _appDbContext.Publishers
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (publisher == null)
        {
            return ApiResponse<bool>.Failure("The Publisher does not exist");
        }

        // Name
        if (request.Name != null)
        {
            var name = request.Name.Trim();
            
            if (publisher.Name != name)
            {
                var isNewPublisherNameExist = await _appDbContext.Publishers
                    .AnyAsync(c =>
                            c.Id != id &&
                            c.Name == name,
                        cancellationToken);
                
                if (isNewPublisherNameExist)
                {
                    return ApiResponse<bool>.Failure(
                        "The New Name of Publisher already exists");
                }
                publisher.Name = name;
            }
        }
        
        var oldImgUrl = publisher.ImgUrl;
        string? publisherImgUrl = null;
        
        // Image
        if (request.ProfilePicture != null)
        {
            try
            {
                publisherImgUrl = await _fileService.SaveAsync(request.ProfilePicture, "Publishers",
                    cancellationToken: cancellationToken);
                
                publisher.ImgUrl = publisherImgUrl;
            }
            catch (ArgumentException ex)
            {
                if (publisherImgUrl != null)
                    await _fileService.DeleteAsync(publisherImgUrl);
                return ApiResponse<bool>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                if (publisherImgUrl != null)
                    await _fileService.DeleteAsync(publisherImgUrl);
                _logger.LogError(ex, "Failed to upload Publisher Image for {publisherID}", id);
                return ApiResponse<bool>.Failure("The images could not be saved, try again.");
            }
        }

        // Save database changes
        try
        {
            await _appDbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            if (publisherImgUrl != null)
            {
                await _fileService.DeleteAsync(publisherImgUrl);
            }

            _logger.LogError(ex,
                "Failed to update Publisher {PublisherId}", id);

            return ApiResponse<bool>.Failure("Failed to update Publisher.");
        }

        // Delete old image after successful database update
        if (oldImgUrl != null && publisher.ImgUrl != oldImgUrl)
        {
            try
            {
                await _fileService.DeleteAsync(oldImgUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to delete old Publisher image for {PublisherId}", id);
            }
        }

        return ApiResponse<bool>.Success(true);
    }

    public async Task<ApiResponse<bool>> DeletePublisher(Guid id, CancellationToken cancellationToken = default)
    {
        var publisher = await _appDbContext.Publishers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken: cancellationToken);
       
        if (publisher == null)
        {
            return ApiResponse<bool>.Failure("The Publisher does not exist");
        }
        
        var hasBooks = await _appDbContext.Books
            .AnyAsync(p => p.PublisherId == id,
                cancellationToken);

        if (hasBooks)
        {
            return ApiResponse<bool>.Failure(
                "Cannot delete a Publisher that Has Books");
        }
       
        publisher.IsDeleted = true;
        return await _appDbContext.SaveChangesAsync(cancellationToken) > 0 ? ApiResponse<bool>.Success(true) : ApiResponse<bool>.Failure("The Publisher Deleting failed, Try Again.");

    }
}