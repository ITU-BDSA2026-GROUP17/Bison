namespace Bison.Database.Services;

/// <summary>
/// Service to handle pictures.
/// <br/> Does not contain DeletePhotoAsync though it is possible to delete from the database.
/// </summary>
public interface IPictureService
{
    /// <summary>
    /// Save a given photo to the database.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <returns>The path of where the photo is stored.</returns>
    public Task<string?> SavePhotoAsync(string fileName, Stream photoStream);
}
