using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Borrow;
using BazarPlatform.Application.DTOs.Borrow.requests;
using BazarPlatform.Application.Interfaces.Common;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BazarPlatform.Application.Services;


public class BorrowService(IAppDbContext appDbContext, ICurrentUser currentUser, ILogger<BorrowService> logger) : IBorrowService
{
    
    private readonly IAppDbContext _appDbContext = appDbContext;
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly ILogger<BorrowService> _logger = logger;

    // TODO: Make they in table in database (LibrarySettings)
    private const decimal DefaultServiceAmount = 2000m;
    private const int PickupExpiryHours = 48;

    private static readonly BorrowingStatus[] CancellableStatuses =
    [
        BorrowingStatus.Pending,
        BorrowingStatus.Preparing,
        BorrowingStatus.ReadyForPickup
    ];
    private static readonly BorrowingStatus[] ReassignableStatuses =
    [
        BorrowingStatus.Preparing,
    ];
    
    // Private Helpers
    private async Task<Guid?> TryReserveBookCopyAsync(Guid bookId, Guid? excludedCopyId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _appDbContext.BookCopies
            .Where(x =>
                x.BookId == bookId &&
                x.Status == BookCopyStatus.Available);

        if (excludedCopyId.HasValue)
        {
            query = query.Where(x => x.Id != excludedCopyId.Value);
        }

        var availableCopyIds = await query
            .OrderBy(x => x.Id)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        foreach (var copyId in availableCopyIds)
        {
            var affectedRows = await _appDbContext.BookCopies
                .Where(x =>
                    x.Id == copyId &&
                    x.Status == BookCopyStatus.Available)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        x => x.Status,
                        BookCopyStatus.Reserved),
                    cancellationToken);

            if (affectedRows == 1)
                return copyId;
        }

        return null;
    }
    private async Task<bool> TryUpdateBookCopyStatusAsync(Guid copyId, BookCopyStatus expectedStatus, 
        BookCopyStatus newStatus,
        CancellationToken cancellationToken = default)
    {
        var affectedRows = await _appDbContext.BookCopies
            .Where(x =>
                x.Id == copyId &&
                x.Status == expectedStatus)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.Status,
                    newStatus),
                cancellationToken);

        return affectedRows == 1;
    }
    
    public async Task<ApiResponse<BorrowDto>> ReserveBook(Guid bookId, CancellationToken cancellationToken = default)
    {
        var book = await _appDbContext.Books
        .Where(x => x.Id == bookId)
        .Select(x => new
        {
            x.Id,
            x.CanBorrow
        })
        .FirstOrDefaultAsync(cancellationToken);

        if (book == null)
        {
            return ApiResponse<BorrowDto>.Failure( "The Book not found");
        }

        if (!book.CanBorrow)
        {
            return ApiResponse<BorrowDto>.Failure( "The Book is not borrowable");
        }

        var hasCopies = await _appDbContext.BookCopies.AnyAsync(x => x.BookId == bookId, cancellationToken);
        if (!hasCopies)
        {
            return ApiResponse<BorrowDto>.Failure( "The Book doesn't have any copies");
        }

        await using var transaction = await _appDbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            // Reserve one available copy
            var copyId = await TryReserveBookCopyAsync(
            bookId,
            cancellationToken: cancellationToken);

            if (copyId == null)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return ApiResponse<BorrowDto>.Failure( "All book copies are currently unavailable");
            }

            var borrow = new Borrowing
            {
                UserId = _currentUser.UserId!.Value,
                BookCopyId = copyId.Value,
                CreatedAt = DateTime.UtcNow,
                Status = BorrowingStatus.Pending,
                ServiceAmount = DefaultServiceAmount
            };

            _appDbContext.Borrowings.Add(borrow);
            await _appDbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            var dto = new BorrowDto
            {
                Id = borrow.Id,
                Status = borrow.Status,
                ServiceAmount = borrow.ServiceAmount,
                BookId = bookId,
                BookCopyId = copyId.Value
            };
            return ApiResponse<BorrowDto>.Success(dto);
        }
        catch (OperationCanceledException)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            _logger.LogError(ex, "Failed to reserve book {BookId}", bookId);
            return ApiResponse<BorrowDto>.Failure( "Failed to create Borrow, try again");
        }

    }

    // Made it Atomic Update Bcz , Can happen (AcceptBorrow by Admin) At Same time For cancelBorrow, so Solve it here 
    public async Task<ApiResponse<bool>> CancelBorrow(Guid borrowId, CancellationToken cancellationToken = default)
    {
        // 1. Get Borrowing
        var borrow = await _appDbContext.Borrowings
        .Where(x => x.Id == borrowId)
        .Select(x => new
        {
            x.UserId,
            x.BookCopyId
        })
        .FirstOrDefaultAsync(cancellationToken);

        if (borrow == null)
        {
            return ApiResponse<bool>.Failure( "The Borrow not found");
        }

        if (borrow.UserId != _currentUser.UserId)
        {
            return ApiResponse<bool>.Failure( "You cannot cancel this Borrow");
        }

        await using var transaction =
        await _appDbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            var affectedRows = await _appDbContext.Borrowings
                .Where(x =>
                x.Id == borrowId &&
                x.UserId == _currentUser.UserId &&
                x.BookCopyId == borrow.BookCopyId &&
                CancellableStatuses.Contains(x.Status))
                .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.Status,
                    BorrowingStatus.Cancelled),
                cancellationToken);

            if (affectedRows == 0)
            {
                await transaction.RollbackAsync(CancellationToken.None);

                return ApiResponse<bool>.Failure( "The Borrow can no longer be cancelled");
            }

            // Release the old copy
            var released = await TryUpdateBookCopyStatusAsync(
                borrow.BookCopyId, BookCopyStatus.Reserved, BookCopyStatus.Available, cancellationToken);
            if (!released)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return ApiResponse<bool>.Failure( "Failed to release the BookCopy");
            }

            await transaction.CommitAsync(cancellationToken);

            return ApiResponse<bool>.Success(true);
        }
        catch (OperationCanceledException)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            _logger.LogError(ex, "Failed to cancel Borrow {BorrowId}", borrowId);
            return ApiResponse<bool>.Failure( "Failed to cancel Borrow, try again");
        }
    }

    // Made it Atomic Update Bcz , Can happen (Cancel by user) At Same time For Reject, so Solve it here 
    public async Task<ApiResponse<bool>> RejectBorrow(Guid borrowId, RejectBorrowRequest request, CancellationToken cancellationToken = default)
    {
        var bookCopyId = await _appDbContext.Borrowings
            .Where(x => x.Id == borrowId)
            .Select(x => (Guid?)x.BookCopyId)
            .FirstOrDefaultAsync(cancellationToken);

        if (bookCopyId == null)
        { 
            return ApiResponse<bool>.Failure("The Borrow not found");
        }

        await using var transaction = await _appDbContext.BeginTransactionAsync(cancellationToken);

        try
        {
            var affectedRows = await _appDbContext.Borrowings
                .Where(x =>
                    x.Id == borrowId && 
                    x.BookCopyId == bookCopyId.Value &&
                    CancellableStatuses.Contains(x.Status))
                .ExecuteUpdateAsync(
                        setters =>
                            setters.SetProperty(
                                x => x.Status,
                                BorrowingStatus.Rejected)
                            .SetProperty(
                                x => x.Note,
                                request.Notes),
                        cancellationToken);

            if (affectedRows == 0) 
            {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return ApiResponse<bool>.Failure( "The Borrow can no longer be rejected"); 
            }

            var newCopyStatus =
                request.NewCopyStatus ?? BookCopyStatus.Available;

            var released = await TryUpdateBookCopyStatusAsync(
                bookCopyId.Value,
                BookCopyStatus.Reserved,
                newCopyStatus,
                cancellationToken);

            if (!released)
            {
                await transaction.RollbackAsync(CancellationToken.None);

                return ApiResponse<bool>.Failure( "Failed to release the BookCopy ! ");
            }

            await transaction.CommitAsync(cancellationToken);

            return ApiResponse<bool>.Success(true);
        }
        catch (OperationCanceledException)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(CancellationToken.None);

            _logger.LogError(ex, "Failed to reject Borrow {BorrowId}", borrowId);

            return ApiResponse<bool>.Failure( "Failed to reject Borrow, try again");
        }
    }

    public async Task<ApiResponse<bool>> StartPreparing(Guid borrowId, CancellationToken cancellationToken = default)
    {
        var affectedRows = await _appDbContext.Borrowings
            .Where(x =>
                x.Id == borrowId &&
                x.Status == BorrowingStatus.Pending &&
                x.BookCopy.Status == BookCopyStatus.Reserved)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.Status,
                    BorrowingStatus.Preparing),
                cancellationToken);

        if (affectedRows == 0)
        {
            return ApiResponse<bool>.Failure( "The Borrow not found or cannot be prepared");
        }

        return ApiResponse<bool>.Success(true);
    }
    
   public async Task<ApiResponse<BorrowDto>> ReassignCopy(Guid borrowId, ReassignCopyRequest request, CancellationToken cancellationToken = default) 
   {
        var borrow = await _appDbContext.Borrowings
            .Where(x => x.Id == borrowId)
            .Select(x => new
            {
                x.Id,
                x.BookCopyId,
                x.BookCopy.BookId,
                x.ServiceAmount
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (borrow == null)
        {
            return ApiResponse<BorrowDto>.Failure( "The Borrow could not be found");
        }

        await using var transaction = await _appDbContext.BeginTransactionAsync(cancellationToken);

        try
        {
            // 1. Reserve a replacement copy
            var newCopyId = await TryReserveBookCopyAsync(borrow.BookId, borrow.BookCopyId, cancellationToken);

            if (newCopyId == null) 
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return ApiResponse<BorrowDto>.Failure( "No available replacement copy, Try again later.");
            }

            // 2. Update Borrowing atomically
            var affectedBorrowRows = await _appDbContext.Borrowings
                .Where(x =>
                    x.Id == borrowId &&
                    x.BookCopyId == borrow.BookCopyId &&
                    ReassignableStatuses.Contains(x.Status))
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(
                            x => x.BookCopyId,
                            newCopyId.Value)
                        .SetProperty(
                            x => x.Status,
                            BorrowingStatus.Preparing)
                        .SetProperty(x => x.Note, request.NotesForBorrow),
                    cancellationToken);

            if (affectedBorrowRows == 0)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return ApiResponse<BorrowDto>.Failure( "Borrow cannot be reassigned in its current state");
            }

            // 3. Release the old copy
            var released = await TryUpdateBookCopyStatusAsync(
                borrow.BookCopyId,
                BookCopyStatus.Reserved,
                request.OldCopyStatus,
                cancellationToken);

            if (!released)
            {
                await transaction.RollbackAsync(CancellationToken.None);

                return ApiResponse<BorrowDto>.Failure( "Failed to update the old BookCopy");
            }

            // 4. Commit all operations
            await transaction.CommitAsync(cancellationToken);

            var dto = new BorrowDto
            {
                Id = borrow.Id,
                Status = BorrowingStatus.Preparing,
                ServiceAmount = borrow.ServiceAmount,
                BookId = borrow.BookId,
                BookCopyId = newCopyId.Value
            };

            return ApiResponse<BorrowDto>.Success(dto);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(CancellationToken.None);

            _logger.LogError(ex, "Failed to reassign BookCopy for Borrow {BorrowId}", borrowId);

            return ApiResponse<BorrowDto>.Failure( "Cannot reassign new copy, try again");
        } 
   }
  
   public async Task<ApiResponse<bool>> MarkReadyForPickup(Guid borrowId, CancellationToken cancellationToken = default)
   {
       
       var pickupDeadline = DateTime.UtcNow.AddHours(PickupExpiryHours);
       var affectedRows = await _appDbContext.Borrowings
           .Where(x =>
               x.Id == borrowId &&
               x.Status == BorrowingStatus.Preparing &&
               x.BookCopy.Status == BookCopyStatus.Reserved)
           .ExecuteUpdateAsync(
               setters => setters
                   .SetProperty(
                       x => x.Status,
                       BorrowingStatus.ReadyForPickup)
                   .SetProperty(
                       x => x.PickupDeadline,
                       pickupDeadline),
               cancellationToken);

       if (affectedRows == 0)
       {
           return ApiResponse<bool>.Failure(
               "The Borrow cannot be marked ReadyForPickup");
       }

       return ApiResponse<bool>.Success(true);
   }
   
   public async Task<ApiResponse<bool>> MarkExpiredPickup(Guid borrowId, CancellationToken cancellationToken = default)
    {
        var bookCopyId = await _appDbContext.Borrowings.Where(x => x.Id == borrowId)
            .Select(x => (Guid?)x.BookCopyId)
            .FirstOrDefaultAsync(cancellationToken);

        if (bookCopyId == null)
        {
            return ApiResponse<bool>.Failure( "The Borrow could not be found");
        }

        var now = DateTime.UtcNow;
        await using var transaction = await _appDbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            // 1. Expire only if deadline has passed
            var affectedBorrowRows = await _appDbContext.Borrowings
                .Where(x =>
                    x.Id == borrowId &&
                    x.BookCopyId == bookCopyId.Value &&
                    x.Status == BorrowingStatus.ReadyForPickup &&
                    x.PickupDeadline < now)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        x => x.Status,
                        BorrowingStatus.Expired),
                    cancellationToken);

            if (affectedBorrowRows == 0)
            {
                await transaction.RollbackAsync(CancellationToken.None);

                return ApiResponse<bool>.Failure("The Borrow is not expired or its status changed");
            }

            // 2. Release the copy
            var released = await TryUpdateBookCopyStatusAsync(
                bookCopyId.Value,
                BookCopyStatus.Reserved,
                BookCopyStatus.Available,
                cancellationToken);

            if (!released)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return ApiResponse<bool>.Failure( "Failed to release the BookCopy");
            }

            // 3. Commit
            await transaction.CommitAsync(cancellationToken);

            return ApiResponse<bool>.Success(true);
        }
        catch (OperationCanceledException)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(CancellationToken.None);

            _logger.LogError(ex, "Failed to expire Borrow {BorrowId}", borrowId);

            return ApiResponse<bool>.Failure( "Cannot expire the Borrow, try again");
        }
    }
    
}