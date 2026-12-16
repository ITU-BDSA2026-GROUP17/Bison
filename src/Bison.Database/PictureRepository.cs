using Microsoft.Extensions.Options;

namespace Bison.Database;

public class PictureRepositorySettings()
{
    public required string PictureBasePath { get; set; }
}
public class PictureRepository(IOptions<PictureRepositorySettings> options) : IPictureRepository
{
    private readonly string _pictureBasePath = options.Value.PictureBasePath;

    public async Task<string?> SavePhotoAsync(string fileName, Stream photoStream)
    {
        var ext = Path.GetExtension(fileName)
            .ToLowerInvariant()
            .Replace(".", string.Empty);
        var guid = Guid.NewGuid();
        _ = Directory.CreateDirectory(_pictureBasePath);
        var path = Path.Combine(_pictureBasePath, $"{guid}.{ext}");

        await using var stream = File.Create(path);
        await photoStream.CopyToAsync(stream);
        return $"{guid}.{ext}";
    }

    public bool DeletePhoto(string path)
    {
        var finalPath = Path.Combine(_pictureBasePath, path);
        if (!File.Exists(finalPath)) return false;

        File.Delete(finalPath);
        return true;
    }
}
