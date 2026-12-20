namespace Bison.Models;

/// <summary>
/// An Observation has the following attributes:
/// <br/> Id, CreatedAt, UpdatedAt, Author (User), Text, License, Taxon, PicturePath, Comments, and Proposals.
/// </summary>
#pragma warning disable CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()
public sealed class Observation : Post, IEquatable<Observation>
#pragma warning restore CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()
{
    /// <summary>
    /// License associated with the picture associated with the <see cref="PicturePath"/>.
    /// <br/> Must have the same null status as the <see cref="PicturePath"/>.
    /// </summary>
    public License? License { get; set; }
    /// <summary>
    /// The taxon of the animal the user believes is represented in their observation.
    /// </summary>
    public required Taxon Taxon { get; set; }
    /// <summary>
    /// Where the associated picture of this Observation is stored if applicable.
    /// </summary>
    public string? PicturePath { get; set; }

    /// <summary>
    /// Every Comment on this Observation.
    /// </summary>
    public List<Comment> Comments { get; set; } = [];
    /// <summary>
    /// Every Proposal on this Observation.
    /// </summary>
    public List<Proposal> Proposals { get; set; } = [];

    /// <summary>
    /// Checks that another Observation is the same as this Observation.
    /// </summary>
    /// <param name="other">An Observation to compare against this Observation.</param>
    /// <returns>True, if equal. False, otherwise.</returns>
    public bool Equals(Observation? other)
    {
        return base.Equals(other);
    }

    /// <summary>
    /// Required function from IEquatable.
    /// <br/> If the given object is an Observation, calls <see cref="Equals(Observation)"/>.
    /// Else, the object is not equal.
    /// </summary>
    /// <param name="obj">An object to compare against this Observation.</param>
    /// <returns>True, if equal. False, otherwise.</returns>
    public override bool Equals(object? obj)
    {
        return obj is Observation other && Equals(other);
    }

    /// <returns>Taxon associated with this Observation.</returns>
    public Taxon GetTaxon()
    {
        return Taxon;
    }

    /// <summary>
    /// Locates the FileStream of the picture associated with this Observation.
    /// </summary>
    /// <returns>Null if no PicturePath, else the FileStream.</returns>
    public FileStream? GetPicture()
    {
        try
        {
            return File.OpenRead(PicturePath!); // We will catch null exceptions anyway.
        }
        catch
        {
            return null;
        }
    }
}
