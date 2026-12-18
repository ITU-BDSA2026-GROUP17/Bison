namespace Bison.Database.Services;

public interface IPictureService
{
    public Task<string?> SavePhotoAsync(string fileName, Stream photoStream);
}
