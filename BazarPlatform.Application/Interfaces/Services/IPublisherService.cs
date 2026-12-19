using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Publisher;
using BazarPlatform.Application.DTOs.Publisher.Requests;

namespace BazarPlatform.Application.Interfaces.Services;

public interface IPublisherService
{
    // Member & Librarian
    Task<ApiResponse<List<PublisherDto>>> GetAllPublishers(CancellationToken cancellationToken = default);
    Task<ApiResponse<PublisherDto>> GetPublisherById(Guid id, CancellationToken cancellationToken = default);
    
    // Librarian
    Task<ApiResponse<PublisherDto>> CreatePublisher(CreatePublisherRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> UpdatePublisher(Guid id ,UpdatePublisherRequest request, CancellationToken cancellationToken =  default);
    Task<ApiResponse<bool>> DeletePublisher(Guid id, CancellationToken cancellationToken = default);

}