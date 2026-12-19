
using Bison.Models;

namespace Bison.Database.Services;

/// <summary>
/// Service to handle Taxons.
/// </summary>
public class TaxonService(IDatabaseRepository databaseRepository) : ITaxonService
{
    /// <summary>
    /// Used to store data in the database.
    /// </summary>
    private readonly IDatabaseRepository _repository = databaseRepository;

    /// <summary>
    /// Get the Taxon related to the provided id.
    /// </summary>
    /// <param name="taxonId">DWC_Id of the taxon.</param>
    /// <returns>The TaxonDTO of the Taxon.</returns>
    public async Task<TaxonDTO?> GetTaxonByIdAsync(string taxonId)
    {
        var taxon = await _repository.GetTaxonByDWCId(taxonId);
        return taxon is not null ? ITaxonService.ToTaxonDTO(taxon) : null;
    }

    /// <summary>
    /// Get the Taxon with the provided plain or common name.
    /// </summary>
    /// <param name="vernacularName">The plain or common name of the taxon.</param>
    /// <returns>The TaxonDTO of the Taxon.</returns>
    public async Task<TaxonDTO?> GetTaxonByVernacularNameAsync(string vernacularName)
    {
        if (vernacularName is null)
        {
            return null; // there are multiple, and therefore we will not return any
        }
        var taxon = await _repository.GetTaxonByVernacularName(vernacularName);
        return taxon is not null ? ITaxonService.ToTaxonDTO(taxon) : null;
    }

    /// <summary>
    /// Get all taxons.
    /// </summary>
    /// <returns>List of the TaxonDTOs of every Taxon.</returns>
    public async Task<List<TaxonDTO>> GetTaxonsAsync(int? limit = null, int? skip = null)
    {
        return [..
            (await _repository.GetTaxons(limit, skip))
            .Select(ITaxonService.ToTaxonDTO)
        ];
    }

    /// <summary>
    /// Turn a TaxonDTO into a Taxon.
    /// </summary>
    /// <param name="taxonDto">A TaxonDTO</param>
    /// <returns>The Taxon.</returns>
    public Task<Taxon?> ToTaxonAsync(TaxonDTO taxonDTO)
    {
        return _repository.GetTaxonByDWCId(taxonDTO.DwCId);
    }
}
