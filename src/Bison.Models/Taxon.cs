namespace Bison.Models;

/// <summary>
/// A taxon represents an animal. Has a super (parent) taxon, direct sub (child) taxons, and the following attributes:
/// <br/> Id, DWC_TaxonId, and VernacularName.
/// </summary>
#pragma warning disable CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()
public sealed class Taxon : IEquatable<Taxon>
#pragma warning restore CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()
{
    /// <summary>
    /// Our Id of this Taxon.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// The given Id of this Taxon.
    /// </summary>
    public required string DWC_TaxonId { get; set; }
    /// <summary>
    /// The plain or common name of this Taxon if applicable.
    /// </summary>
    public required string? VernacularName { get; set; }

    /// <summary>
    /// The super-taxon of this Taxon.
    /// </summary>
    public required Taxon? Parent { get; set; }
    /// <summary>
    /// The direct sub-taxons of this Taxon.
    /// </summary>
    public List<Taxon> Children { get; set; } = [];

    /// <summary>
    /// Checks that another Taxon is the same as this Taxon.
    /// </summary>
    /// <param name="other">A Taxon to compare against this Taxon.</param>
    /// <returns>True, if equal. False, otherwise.</returns>
    public bool Equals(Taxon? other)
    {
        return other is null ?
            this is null :
            this is not null && Id == other.Id &&
                DWC_TaxonId == other.DWC_TaxonId &&
                VernacularName == other.VernacularName;
    }

    /// <summary>
    /// Required function from IEquatable.
    /// <br/> If the given object is a Taxon, calls <see cref="Equals(Taxon)"/>.
    /// Else, the object is not equal.
    /// </summary>
    /// <param name="obj">An object to compare against this Taxon.</param>
    /// <returns>True, if equal. False, otherwise.</returns>
    public override bool Equals(object? obj)
    {
        return obj is Taxon other && Equals(other);
    }

    /// <summary>
    /// Checks if this Taxon is a sub-taxon of another Taxon.
    /// </summary>
    /// <param name="ancestor">A Taxon to compare this Taxon to.</param>
    /// <returns>True, if this taxon is a sub-taxon or equal to the given Taxon. False, otherwise.</returns>
    public bool IsSubTaxon(Taxon ancestor)
    {
        return
            Id == ancestor.Id ||
            (Parent is not null && Parent.IsSubTaxon(ancestor));
    }
}
