using BazarPlatform.Application.Interfaces.Common;

namespace BazarPlatform.Infrastructure.Data;

using Microsoft.EntityFrameworkCore.Storage;

public class EfAppTransaction(IDbContextTransaction transaction) : IAppTransaction
{
    private readonly IDbContextTransaction _transaction = transaction;

    public Task CommitAsync(
        CancellationToken cancellationToken = default)
    {
        return _transaction.CommitAsync(cancellationToken);
    }

    public Task RollbackAsync(
        CancellationToken cancellationToken = default)
    {
        return _transaction.RollbackAsync(cancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        return _transaction.DisposeAsync();
    }
}