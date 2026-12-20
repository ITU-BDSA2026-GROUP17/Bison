namespace Bison.Database.Exceptions;

/// <summary>
/// Represents that there is no Taxon with the given DWC id.
/// </summary>
/// <param name="taxonId">The DWC id which does not belong to a Taxon.</param>
public class TaxonIdDoesNotExistException(string taxonId) : Exception($"Taxon with ID {taxonId} does not exist")
{
    /// <exclude />
    public readonly string TaxonId = taxonId;
}
