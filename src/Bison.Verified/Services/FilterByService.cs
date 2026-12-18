namespace Bison.Verified.Services;

using Bison.Models;

public class FilterByService
{
    public static IList<Observation> FilterByTaxon(Taxon root, IEnumerable<Observation> observations)
    {
        var obsArray = observations as Observation[] ?? [.. observations];
        return [.. __default.FilterBy(root, new Dafny.ArraySequence<Observation>(obsArray))];
    }
}
