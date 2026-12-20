using Bison.Models;

namespace Bison.Database.Services;

/// <summary>
/// Provides the base for a Service to handle Taxons.
/// </summary>
public interface ITaxonService
{
    /// <summary>
    /// Get the Taxon that has the provided DWC id.
    /// </summary>
    /// <param name="taxonId">DWC id of the taxon.</param>
    /// <returns>The TaxonDTO of the Taxon.</returns>
    public Task<TaxonDTO?> GetTaxonByIdAsync(string taxonId);
    /// <summary>
    /// Get the Taxon that has the provided plain or common (vernacular) name.
    /// </summary>
    /// <param name="vernacularName">The plain or common name of the taxon.</param>
    /// <returns>The TaxonDTO of the Taxon.</returns>
    public Task<TaxonDTO?> GetTaxonByVernacularNameAsync(string vernacularName);
    /// <summary>
    /// Get all taxons.
    /// </summary>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>List of the TaxonDTOs of every Taxon.</returns>
    public Task<List<TaxonDTO>> GetTaxonsAsync(int? limit = null, int? skip = null);

    /// <summary>
    /// Turn a Taxon into a TaxonDTO.
    /// </summary>
    /// <param name="taxon">A Taxon.</param>
    /// <returns>The TaxonDTO.</returns>
    public static TaxonDTO ToTaxonDTO(Taxon taxon)
    {
        return new TaxonDTO(
            taxon.DWC_TaxonId,
            taxon.VernacularName,
            taxon.Parent?.DWC_TaxonId
        );
    }
    /// <summary>
    /// Turn a TaxonDTO into a Taxon.
    /// </summary>
    /// <param name="taxonDTO">A TaxonDTO</param>
    /// <returns>The Taxon.</returns>
    public Task<Taxon?> ToTaxonAsync(TaxonDTO taxonDTO);
}

/// <summary>
/// Used to communicate a Taxon to the webpage.
/// </summary>
/// <param name="DwCId">The id of the Taxon.</param>
/// <param name="VernacularName">The plain or common name of the Taxon.</param>
/// <param name="ParentId">The id of the Taxon's super-taxon.</param>
public record TaxonDTO(string DwCId, string? VernacularName, string? ParentId);
