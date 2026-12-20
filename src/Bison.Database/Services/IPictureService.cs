namespace Bison.Database.Services;

/// <summary>
/// Provides the base for a Service to handle pictures.
/// <br/> Deletion of photos is not supported on this service, please use the IPictureRepository for deletion.
/// </summary>
public interface IPictureService
{
    /// <summary>
    /// Save a given photo to the database.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="photoStream">The stream of the photo.</param>
    /// <returns>The path of where the photo is stored.</returns>
    public Task<string?> SavePhotoAsync(string fileName, Stream photoStream);
}
