
using Bison.Models;

namespace Bison.Database.Services;

/// <summary>
/// Service to handle Taxons.
/// </summary>
/// <param name="databaseRepository">The picture database this service should access.</param>
public class TaxonService(IDatabaseRepository databaseRepository) : ITaxonService
{
    /// <summary>
    /// Used to store data in the database.
    /// </summary>
    private readonly IDatabaseRepository _repository = databaseRepository;

    /// <inheritdoc/>
    public async Task<TaxonDTO?> GetTaxonByIdAsync(string taxonId)
    {
        var taxon = await _repository.GetTaxonByDWCId(taxonId);
        return taxon is not null ? ITaxonService.ToTaxonDTO(taxon) : null;
    }

    /// <inheritdoc/>
    public async Task<TaxonDTO?> GetTaxonByVernacularNameAsync(string vernacularName)
    {
        if (vernacularName is null)
        {
            return null; // there are multiple, and therefore we will not return any
        }
        var taxon = await _repository.GetTaxonByVernacularName(vernacularName);
        return taxon is not null ? ITaxonService.ToTaxonDTO(taxon) : null;
    }

    /// <inheritdoc/>
    public async Task<List<TaxonDTO>> GetTaxonsAsync(int? limit = null, int? skip = null)
    {
        return [..
            (await _repository.GetTaxons(limit, skip))
            .Select(ITaxonService.ToTaxonDTO)
        ];
    }

    /// <inheritdoc/>
    public Task<Taxon?> ToTaxonAsync(TaxonDTO taxonDTO)
    {
        return _repository.GetTaxonByDWCId(taxonDTO.DwCId);
    }
}
