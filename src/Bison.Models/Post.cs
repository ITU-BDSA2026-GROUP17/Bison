namespace Bison.Models;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Superclass of all posts (<see cref="Observation"/> , <see cref="Comment"/>, <see cref="Proposal"/>).
/// </summary>
#pragma warning disable CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()
public class Post : IEquatable<Post>
#pragma warning restore CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()
{
    /// <summary>
    /// The post's id.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// When the post was created.
    /// <br/> Should use ObservationService.DATE_FORMAT for the format.
    /// </summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>
    /// When the post was last updated.
    /// <br/> Should use ObservationService.DATE_FORMAT for the format.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// The <see cref="User"/> that created the post.
    /// </summary>
    public required User Author { get; set; }
    /// <summary>
    /// The text of a post.
    /// <br/> May at most be 512 characters long.
    /// </summary>
    [MaxLength(512)]
    public required string Text { get; set; }

    /// <summary>
    /// Checks that another Post is the same as this Post by id, author, creation, and text.
    /// </summary>
    /// <param name="other">A Post to compare with this Post.</param>
    /// <returns>True, if equal. False, otherwise.</returns>
    public bool Equals(Post? other)
    {
        return other is null ?
            this is null :
            this is not null && Id == other.Id &&
                Author.Equals(other.Author) && CreatedAt.Equals(other.CreatedAt) &&
                Text == other.Text;
    }

    /// <summary>
    /// Required function from IEquatable.
    /// <br/> If the given object is a post, calls <see cref="Equals(Post)"/>.
    /// Else, the object is not equal.
    /// </summary>
    /// <param name="obj">An object to compare with this Post.</param>
    /// <returns>True, if equal. False, otherwise.</returns>
    public override bool Equals(object? obj)
    {
        return obj is Post other && Equals(other);
    }
}
