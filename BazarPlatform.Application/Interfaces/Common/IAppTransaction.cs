namespace BazarPlatform.Application.Interfaces.Common;

public interface IAppTransaction : IAsyncDisposable
{
    Task CommitAsync(
        CancellationToken cancellationToken = default);

    Task RollbackAsync(
        CancellationToken cancellationToken = default);
}