namespace Bison.Database;

public interface IPictureRepository
{
    public Task<string?> SavePhotoAsync(string fileName, Stream photoStream);

    public bool DeletePhoto(string path);
}
