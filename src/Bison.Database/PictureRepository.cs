using System.ComponentModel.DataAnnotations;

using Microsoft.Extensions.Options;

namespace Bison.Database;

public class PictureRepositorySettings()
{
    public const string ConfigurationSectionName = "PictureRepositorySettings";

    [Required]
    public required string BasePath { get; set; }
}
public class PictureRepository(IOptions<PictureRepositorySettings> options) : IPictureRepository
{
    private readonly string _basePath = options.Value.BasePath;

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

    public bool DeletePhoto(string path)
    {
        var finalPath = Path.Combine(_basePath, path);
        if (!File.Exists(finalPath)) return false;

        File.Delete(finalPath);
        return true;
    }
}
