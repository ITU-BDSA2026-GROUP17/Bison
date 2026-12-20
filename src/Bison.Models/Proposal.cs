namespace Bison.Models;

/// <summary>
/// A Proposal has the following attributes:
/// <br/> Id, CreatedAt, UpdatedAt, Author (User), Text, Observation and Taxon.
/// </summary>
#pragma warning disable CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()
public sealed class Proposal : Post, IEquatable<Proposal>
#pragma warning restore CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()
{
    /// <summary>
    /// The Observation this Comment is associated with.
    /// </summary>
    public required Observation Observation { get; set; }
    /// <summary>
    /// The proposed taxon.
    /// </summary>
    public required Taxon Taxon { get; set; }

    /// <summary>
    /// Checks that another Proposal is the same as this Proposal.
    /// </summary>
    /// <param name="other">A Proposal to compare against this Proposal.</param>
    /// <returns>True, if equal. False, otherwise.</returns>
    public bool Equals(Proposal? other)
    {
        return base.Equals(other) &&
                Observation.Equals(other.Observation) && Taxon.Equals(other.Taxon);
    }

    /// <summary>
    /// Required function from IEquatable.
    /// <br/> If the given object is a Proposal, calls <see cref="Equals(Proposal)"/>.
    /// Else, the object is not equal.
    /// </summary>
    /// <param name="obj">An object to compare against this Proposal.</param>
    /// <returns>True, if equal. False, otherwise.</returns>
    public override bool Equals(object? obj)
    {
        return obj is Proposal other && Equals(other);
    }
}
