namespace Bison.Verified.Services;

using Bison.Models;

/// <summary>
/// Service to assist in filtering.
/// </summary>
public class FilterByService
{
    /// <summary>
    /// Filters a list of Observations. 
    /// Keeps Observations with the same Taxon as the root or any of the Taxon's sub-taxons.
    /// </summary>
    /// <param name="root">The Taxon to filter by.</param>
    /// <param name="observations">The Observations to be filtered.</param>
    /// <returns>List of filtered Observations with a Taxon equal to the root or a sub-taxon.</returns>
    public static IList<Observation> FilterByTaxon(Taxon root, IEnumerable<Observation> observations)
    {
        var obsArray = observations as Observation[] ?? [.. observations];
        return [.. __default.FilterBy(root, new Dafny.ArraySequence<Observation>(obsArray))];
    }
}
