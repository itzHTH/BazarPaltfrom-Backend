using BazarPlatform.Application.Common.Models;

namespace BazarPlatform.Application.Interfaces.Infrastructure;

public interface IFileService
{
    Task<string> SaveAsync(
        UploadedFile file,
        string folderName,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(string relativePath);
}