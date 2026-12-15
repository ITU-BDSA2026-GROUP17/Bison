using Microsoft.Extensions.Configuration;

namespace Bison.Database;

public class PictureRepository(IConfiguration options) : IPictureRepository
{
    private readonly string _pictureBasePath = options["PictureBasePath"]!;

    public async Task<string?> SavePhotoAsync(string fileName, Stream photoStream)
    {
        var ext = Path.GetExtension(fileName)
            .ToLowerInvariant()
            .Replace(".", string.Empty);
        var guid = Guid.NewGuid();
        Directory.CreateDirectory(_pictureBasePath);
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
