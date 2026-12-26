using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Borrow;
using BazarPlatform.Application.DTOs.Borrow.requests;

namespace BazarPlatform.Application.Interfaces.Services;

public interface IBorrowService
{
    // User Services
    public Task<ApiResponse<BorrowDto>> ReserveBook(Guid bookId, CancellationToken cancellationToken = default);
    public Task<ApiResponse<bool>> CancelBorrow(Guid borrowId, CancellationToken cancellationToken = default);
    
    // Librarian Services
    public Task<ApiResponse<bool>> RejectBorrow(Guid borrowId, RejectBorrowRequest request, CancellationToken cancellationToken = default);
    public Task<ApiResponse<bool>> StartPreparing(Guid borrowId, CancellationToken cancellationToken = default);
    public Task<ApiResponse<BorrowDto>> ReassignCopy(Guid borrowId,ReassignCopyRequest request, CancellationToken cancellationToken = default);
    public Task<ApiResponse<bool>> MarkReadyForPickup(Guid borrowId, CancellationToken cancellationToken = default);
    public Task<ApiResponse<bool>> MarkExpiredPickup(Guid borrowId, CancellationToken cancellationToken = default);

}