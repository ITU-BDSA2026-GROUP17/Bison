using Microsoft.Extensions.Configuration;

namespace Bison.Database.Services;

public class PictureService(IPictureRepository repository) : IPictureService
{
    private readonly IPictureRepository _repository = repository;

    public async Task<string?> SavePhotoAsync(string fileName, Stream photoStream)
    {
        return await _repository.SavePhotoAsync(fileName, photoStream);
    }
}
