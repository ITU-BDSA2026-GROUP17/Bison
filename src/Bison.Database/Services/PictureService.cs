namespace Bison.Database.Services;

/// <summary>
/// Service to handle pictures.
/// <br/> Does not contain DeletePhotoAsync though it is possible to do so from the database.
/// </summary>
public class PictureService(IPictureRepository repository) : IPictureService
{
    /// <summary>
    /// Used to store data in the database.
    /// </summary>
    private readonly IPictureRepository _repository = repository;

    /// <summary>
    /// Save a given photo to the database.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="photoStream">The photoStream.</param>
    /// <returns>The path of where the photo is stored.</returns>
    public async Task<string?> SavePhotoAsync(string fileName, Stream photoStream)
    {
        return await _repository.SavePhotoAsync(fileName, photoStream);
    }
}
