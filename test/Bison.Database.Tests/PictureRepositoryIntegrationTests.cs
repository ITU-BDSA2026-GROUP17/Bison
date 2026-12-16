namespace Bison.Database.Tests;

using Microsoft.Extensions.Options;

public class PictureRepositoryIntegrationTests
{
    private static bool CompareByBytes(string firstFilePath, string secondFilePath)
    {
        const int bufferSize = 1024;
        using var stream1 = new FileStream(firstFilePath, FileMode.Open, FileAccess.Read);
        using var stream2 = new FileStream(secondFilePath, FileMode.Open, FileAccess.Read);
        if (stream1.Length != stream2.Length)
        {
            return false;
        }
        Span<byte> buffer1 = new byte[bufferSize];
        Span<byte> buffer2 = new byte[bufferSize];
        while (true)
        {
            var bytesRead1 = stream1.Read(buffer1);
            var bytesRead2 = stream2.Read(buffer2);
            if (bytesRead1 != bytesRead2)
            {
                return false;
            }
            if (bytesRead1 == 0)
            {
                return true;
            }
            if (!buffer1.SequenceEqual(buffer2))
            {
                return false;
            }
        }
    }

    [Fact]
    public async Task CanSavePhotoTest()
    {
        // Arrange
        var rootDir = Environment.CurrentDirectory;
        while (!File.Exists(Path.Combine(rootDir, "Bison.sln")))
        {
            rootDir = Path.GetDirectoryName(rootDir);
        }

        var folderGUID = Guid.NewGuid();
        var baseTempPath = Path.Combine(Path.GetTempPath(), folderGUID.ToString());
        using var file = new FileStream(Path.Combine(rootDir, "pictures/heron.jpg"), FileMode.Open, FileAccess.Read);
        var settings = new PictureRepositorySettings
        {
            PictureBasePath = baseTempPath,
        };
        var options = Options.Create(settings);
        var repo = new PictureRepository(options);

        // Act
        var path = await repo.SavePhotoAsync("heron.jpg", file);


        // Assert
        file.Close();
        File.Exists(Path.Combine(baseTempPath, path)).Should().BeTrue();
        CompareByBytes(Path.Combine(rootDir, "pictures/heron.jpg"), Path.Combine(baseTempPath, path)).Should().BeTrue();

        Directory.Delete(baseTempPath, true);
    }

    [Fact]
    public async Task CanDeleteSavedPhotoTest()
    {
        // Arrange
        var rootDir = Environment.CurrentDirectory;
        while (!File.Exists(Path.Combine(rootDir, "Bison.sln")))
        {
            rootDir = Path.GetDirectoryName(rootDir);
        }

        var folderGUID = Guid.NewGuid();
        var baseTempPath = Path.Combine(Path.GetTempPath(), folderGUID.ToString());
        using var file = new FileStream(Path.Combine(rootDir, "pictures/heron.jpg"), FileMode.Open, FileAccess.Read);
        var settings = new PictureRepositorySettings
        {
            PictureBasePath = baseTempPath,
        };
        var options = Options.Create(settings);
        var repo = new PictureRepository(options);
        var path = await repo.SavePhotoAsync("heron.jpg", file);
        // Just to make sure it was arranged properly
        File.Exists(Path.Combine(baseTempPath, path)).Should().BeTrue();

        // Act
        repo.DeletePhoto(path);

        // Assert
        File.Exists(Path.Combine(baseTempPath, path)).Should().BeFalse();

        Directory.Delete(baseTempPath, true);
    }
}
