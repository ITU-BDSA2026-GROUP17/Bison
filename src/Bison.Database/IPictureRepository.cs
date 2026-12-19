namespace Bison.Database;

/// <summary>
/// Handles adding photos to the database.
/// </summary>
public interface IPictureRepository
{
    /// <summary>
    /// Save a given photo to the database.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <returns>The path of where the photo is stored.</returns>
    public Task<string?> SavePhotoAsync(string fileName, Stream photoStream);

    /// <summary>
    /// Delete a given photo.
    /// </summary>
    /// <param name="path">Where the photo is stored.</param>
    /// <returns>True if the deletion was successful.</returns>
    public bool DeletePhoto(string path);
}
