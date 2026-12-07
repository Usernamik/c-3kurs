using Application.Common.Interfaces;
using Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Infrastructure.Storage;

public class LocalFileStorage(IOptions<FileStorageSettings> settings) : IFileStorage
{
    private readonly string _rootPath = Path.GetFullPath(
        settings.Value.RootPath,
        AppContext.BaseDirectory);

    public async Task<string> SaveAsync(
        Guid apartmentId,
        Guid imageId,
        string extension,
        Stream content,
        CancellationToken cancellationToken)
    {
        var relativePath = GetRelativePath(apartmentId, imageId, extension);
        var fullPath = Path.Combine(_rootPath, relativePath);

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file, cancellationToken);

        return relativePath.Replace(Path.DirectorySeparatorChar, '/');
    }

    public Task<Stream?> OpenReadAsync(
        Guid apartmentId,
        Guid imageId,
        string extension,
        CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(_rootPath, GetRelativePath(apartmentId, imageId, extension));

        return Task.FromResult<Stream?>(File.Exists(fullPath) ? File.OpenRead(fullPath) : null);
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(_rootPath, path.Replace('/', Path.DirectorySeparatorChar));

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    private static string GetRelativePath(Guid apartmentId, Guid imageId, string extension) =>
        Path.Combine(apartmentId.ToString(), $"{imageId}{extension}");
}
