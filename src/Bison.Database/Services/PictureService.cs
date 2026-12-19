namespace Bison.Database.Services;

/// <inheritdoc cref="IPictureService"/>
public class PictureService(IPictureRepository repository) : IPictureService
{
    /// <summary>
    /// Used to store data in the database.
    /// </summary>
    private readonly IPictureRepository _repository = repository;

    /// <inheritdoc/>
    public async Task<string?> SavePhotoAsync(string fileName, Stream photoStream)
    {
        return await _repository.SavePhotoAsync(fileName, photoStream);
    }
}
