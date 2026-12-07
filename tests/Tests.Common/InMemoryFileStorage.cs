using Application.Common.Interfaces;

namespace Tests.Common;

public record StoredFile(Guid ApartmentId, Guid ImageId, string Extension, byte[] Content, string Path);

public class InMemoryFileStorage : IFileStorage
{
    public List<StoredFile> Files { get; } = [];

    public async Task<string> SaveAsync(
        Guid apartmentId,
        Guid imageId,
        string extension,
        Stream content,
        CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);

        var path = GetPath(apartmentId, imageId, extension);
        Files.Add(new StoredFile(apartmentId, imageId, extension, buffer.ToArray(), path));

        return path;
    }

    public Task<Stream?> OpenReadAsync(
        Guid apartmentId,
        Guid imageId,
        string extension,
        CancellationToken cancellationToken)
    {
        var path = GetPath(apartmentId, imageId, extension);
        var file = Files.FirstOrDefault(stored => stored.Path == path);

        return Task.FromResult<Stream?>(file is null ? null : new MemoryStream(file.Content));
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        Files.RemoveAll(file => file.Path == path);

        return Task.CompletedTask;
    }

    private static string GetPath(Guid apartmentId, Guid imageId, string extension) =>
        $"{apartmentId}/{imageId}{extension}";
}
