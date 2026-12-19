using System.ComponentModel.DataAnnotations;

using Microsoft.Extensions.Options;

namespace Bison.Database;

/// <summary>
/// Configures the base settings of the Picture repository. 
/// <br/> Sets the base path of where the pictures are stored.
/// </summary>
public class PictureRepositorySettings()
{
    public const string ConfigurationSectionName = "PictureRepositorySettings";

    [Required]
    public required string BasePath { get; set; }
}
/// <summary>
/// Handles adding photos to the database.
/// </summary>
/// <param name="options">Provides the base path for the pictures' paths</param>
public class PictureRepository(IOptions<PictureRepositorySettings> options) : IPictureRepository
{
    /// <summary>
    /// Where every picture should be located.
    /// </summary>
    private readonly string _basePath = options.Value.BasePath;

    /// <summary>
    /// Save a given photo to the database.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <returns>The path of where the photo is stored.</returns>
    public async Task<string?> SavePhotoAsync(string fileName, Stream photoStream)
    {
        var ext = Path.GetExtension(fileName)
            .ToLowerInvariant()
            .Replace(".", string.Empty);
        var guid = Guid.NewGuid();
        _ = Directory.CreateDirectory(_basePath);
        var path = Path.Combine(_basePath, $"{guid}.{ext}");

        await using var stream = File.Create(path);
        await photoStream.CopyToAsync(stream);
        return $"{guid}.{ext}";
    }

    /// <summary>
    /// Delete a given photo.
    /// </summary>
    /// <param name="path">Where the photo is stored.</param>
    /// <returns>True if the deletion was successful.</returns>
    public bool DeletePhoto(string path)
    {
        var finalPath = Path.Combine(_basePath, path);
        if (!File.Exists(finalPath)) return false;

        File.Delete(finalPath);
        return true;
    }
}
