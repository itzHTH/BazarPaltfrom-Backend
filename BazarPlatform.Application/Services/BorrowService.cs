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

    public async Task<ApiResponse<BorrowDto>> ReserveBook(Guid bookId, CancellationToken cancellationToken = default)
    {
        var book = await _appDbContext.Books.Select(x => new
        {
             x.CanBorrow, x.Id
        }).FirstOrDefaultAsync(x => x.Id == bookId, cancellationToken: cancellationToken);
        if (book == null)
        {
            return ApiResponse<BorrowDto>.Failure("The Book not found");
        }

        if (!book.CanBorrow)
        {
            return ApiResponse<BorrowDto>.Failure("The Book is Not Borrowable");
        }
        
        var hasBookCopies = await _appDbContext.BookCopies
            .AnyAsync(x => x.BookId == bookId, cancellationToken);
        if (!hasBookCopies)
        {
            return ApiResponse<BorrowDto>.Failure(
                "The Book doesn't have any copies");
        }

        BorrowDto? borrowDto;
        await using var transaction = await _appDbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            
            var availableBookCopyIds = await _appDbContext.BookCopies
                .Where(x =>
                    x.BookId == bookId &&
                    x.Status == BookCopyStatus.Available)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            Guid? reservedBookCopyId = null;
            foreach (var copyId in availableBookCopyIds)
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
                {
                    reservedBookCopyId = copyId;
                    break;
                }
            }
            
            if (reservedBookCopyId == null)
            {
                await transaction.RollbackAsync(cancellationToken);

                return ApiResponse<BorrowDto>.Failure(
                    "All book copies are currently unavailable");
            }

            var borrow = new Borrowing
            {
                UserId = _currentUser.UserId!.Value,
                BookCopyId = reservedBookCopyId.Value,
                CreatedAt =  DateTime.UtcNow,
                Status = BorrowingStatus.Pending,
                ServiceAmount = 2000, // TODO: Make LibrarySettings Entity To Hold the BusinessSettings Of Project
            };
            
            _appDbContext.Borrowings.Add(borrow);   
            await _appDbContext.SaveChangesAsync(cancellationToken);

            borrowDto = new BorrowDto
            {
                Id = borrow.Id,
                Status = borrow.Status,
                ServiceAmount = borrow.ServiceAmount,
                BookId = bookId,
                BookCopyId = borrow.BookCopyId,
            };
            await transaction.CommitAsync(cancellationToken);
        }
        catch(Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Failed to reserve book {BookId}", bookId);
            return ApiResponse<BorrowDto>.Failure("Failed to create Borrow, Try again");
        }

        return ApiResponse<BorrowDto>.Success(borrowDto);

    }

    // Made it Atomic Update Bcz , Can happen (AcceptBorrow by Admin) At Same time For cancelBorrow, so Solve it here 
    public async Task<ApiResponse<bool>> CancelBorrow(Guid borrowId, CancellationToken cancellationToken = default)
    {
        // 1. Get Borrowing
       var borrowing = await _appDbContext.Borrowings
           .Where(x => x.Id == borrowId)
           .Select(x => new
           {
               x.UserId,
               x.BookCopyId,
           })
           .AsNoTracking()
        .FirstOrDefaultAsync(
            cancellationToken);

       if (borrowing == null)
        {
           return ApiResponse<bool>.Failure( "The Borrow not found");
        }

        // 2. Check ownership
        if (borrowing.UserId != _currentUser.UserId)
        {
         return ApiResponse<bool>.Failure( "You cannot cancel this Borrow");
        }

        await using var transaction = await _appDbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            // 3. Cancel Borrowing only if its status is allowed
            var affectedBorrowRows = await _appDbContext.Borrowings
            .Where(x =>
                x.Id == borrowId &&
                x.UserId == _currentUser.UserId &&
                (x.Status == BorrowingStatus.Pending ||
                 x.Status == BorrowingStatus.Preparing ||
                 x.Status == BorrowingStatus.ReadyForPickup))
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.Status,
                    BorrowingStatus.Cancelled),
                cancellationToken);

            // 4. Check if Borrowing was canceled
            if (affectedBorrowRows == 0)
            {
                await transaction.RollbackAsync(CancellationToken.None);

                return ApiResponse<bool>.Failure( "The Borrow can no longer be cancelled");
            }

            // 5. Release the BookCopy
            var affectedCopyRows = await _appDbContext.BookCopies
            .Where(x =>
                x.Id == borrowing.BookCopyId &&
                x.Status == BookCopyStatus.Reserved)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.Status,
                    BookCopyStatus.Available),
                cancellationToken);

            // 6. Check if BookCopy was released
            if (affectedCopyRows == 0)
            {
             await transaction.RollbackAsync(CancellationToken.None);
                return ApiResponse<bool>.Failure( "Failed to release the BookCopy");
            }

            // 7. Commit
            await transaction.CommitAsync(cancellationToken);
            return ApiResponse<bool>.Success(true);
        }
        catch (Exception e)
        {
         await transaction.RollbackAsync(CancellationToken.None);
            _logger.LogError(e,
            "Failed to cancel Borrow {BorrowId}", borrowId);
            return ApiResponse<bool>.Failure( "Failed to cancel Borrow, Try again");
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
            return ApiResponse<bool>.Failure(
                "The Borrow not found");
        }
        
        await using var transaction = await _appDbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            // 3. Cancel Borrowing only if its status is allowed
            var affectedBorrowRows = await _appDbContext.Borrowings
            .Where(x =>
                x.Id == borrowId &&
                (x.Status == BorrowingStatus.Pending ||
                 x.Status == BorrowingStatus.Preparing ||
                 x.Status == BorrowingStatus.ReadyForPickup))
            .ExecuteUpdateAsync(
                setters =>
                {
                    setters.SetProperty(
                        x => x.Status,
                        BorrowingStatus.Rejected);
                    setters.SetProperty(x => x.Note, request.Notes);
                },
                cancellationToken);

            // 4. Check if Borrowing was Rejected
            if (affectedBorrowRows == 0)
            {
                await transaction.RollbackAsync(CancellationToken.None);

                return ApiResponse<bool>.Failure( "The Borrow can no longer be Rejected");
            }

            // 5. Release the BookCopy
            var affectedCopyRows = await _appDbContext.BookCopies
            .Where(x =>
                x.Id == bookCopyId &&
                x.Status == BookCopyStatus.Reserved)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.Status,
                    request.NewCopyStatus ?? BookCopyStatus.Available),
                cancellationToken);

            // 6. Check if BookCopy was released
            if (affectedCopyRows == 0)
            {
             await transaction.RollbackAsync(CancellationToken.None);
                return ApiResponse<bool>.Failure( "Failed to release the BookCopy");
            }

            // 7. Commit
            await transaction.CommitAsync(cancellationToken);
            return ApiResponse<bool>.Success(true);
        }
        catch (Exception e)
        {
         await transaction.RollbackAsync(CancellationToken.None);
            _logger.LogError(e,
            "Failed to reject Borrow {BorrowId}", borrowId);
            return ApiResponse<bool>.Failure( "Failed to Reject Borrow, Try again");
        }
    }
}