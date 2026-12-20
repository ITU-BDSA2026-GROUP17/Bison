namespace Bison.Models;

/// <summary>
/// A Comment has the following attributes:
/// <br/> Id, CreatedAt, UpdatedAt, Author (User), Text, and Observation.
/// </summary>
#pragma warning disable CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()
public sealed class Comment : Post, IEquatable<Comment>
#pragma warning restore CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()
{
    /// <summary>
    /// The Observation this Comment is associated with.
    /// </summary>
    public required Observation Observation { get; set; }

    /// <summary>
    /// Checks that another Comment is the same as this Comment.
    /// </summary>
    /// <param name="other">A Comment to compare against this Comment.</param>
    /// <returns>True, if equal. False, otherwise.</returns>
    public bool Equals(Comment? other)
    {
        return base.Equals(other) && Observation.Equals(other.Observation);
    }

    /// <summary>
    /// Required function from IEquatable.
    /// <br/> If the given object is a Comment, calls <see cref="Equals(Comment)"/>.
    /// Else, the object is not equal.
    /// </summary>
    /// <param name="obj">An object to compare against this Comment.</param>
    /// <returns>True, if equal. False, otherwise.</returns>
    public override bool Equals(object? obj)
    {
        return obj is Comment other && Equals(other);
    }
}
