using SEMS.Domain.Interfaces;

namespace SEMS.Infrastructure.FileStorage;

public sealed class LocalFileStorageService(string webRootPath) : IFileStorageService
{
    public async Task<string> SaveAsync(Stream stream, string fileName, string folder, CancellationToken cancellationToken = default)
    {
        var safeName = $"{Guid.NewGuid():N}_{Path.GetFileName(fileName)}";
        var directory = Path.Combine(webRootPath, "uploads", folder);
        Directory.CreateDirectory(directory);
        var fullPath = Path.Combine(directory, safeName);
        await using var output = File.Create(fullPath);
        await stream.CopyToAsync(output, cancellationToken);
        return $"/uploads/{folder}/{safeName}";
    }
}
