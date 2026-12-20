namespace Bison.Database;

/// <summary>
/// Provides the base for a handling adding photos to the database.
/// </summary>
public interface IPictureRepository
{
    /// <summary>
    /// Save a given photo to the database.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="photoStream">The stream of the photo.</param>
    /// <returns>The path of where the photo is stored.</returns>
    public Task<string?> SavePhotoAsync(string fileName, Stream photoStream);

    /// <summary>
    /// Delete a given photo.
    /// </summary>
    /// <param name="path">Where the photo is stored.</param>
    /// <returns>True, if the deletion was successful. False, otherwise.</returns>
    public bool DeletePhoto(string path);
}
