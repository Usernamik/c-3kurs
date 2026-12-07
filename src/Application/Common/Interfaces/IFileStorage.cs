namespace Application.Common.Interfaces;

public interface IFileStorage
{
    Task<string> SaveAsync(
        Guid apartmentId,
        Guid imageId,
        string extension,
        Stream content,
        CancellationToken cancellationToken);

    Task<Stream?> OpenReadAsync(
        Guid apartmentId,
        Guid imageId,
        string extension,
        CancellationToken cancellationToken);

    Task DeleteAsync(string path, CancellationToken cancellationToken);
}
