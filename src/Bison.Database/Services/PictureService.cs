namespace Bison.Database.Services;

/// <summary>
/// Service to handle pictures.
/// <br/> Deletion of photos is not supported on this service, please use the IPictureRepository for deletion.
/// </summary>
/// <param name="repository">The picture database this service should access.</param>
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
