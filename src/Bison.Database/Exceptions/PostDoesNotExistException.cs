namespace Bison.Database.Exceptions;

/// <summary>
/// Represents that there is no post with the given id.
/// </summary>
/// <param name="postId">The id which does not belong to a Post.</param>
public class PostDoesNotExistException(int postId) : Exception($"Post with ID {postId} does not exist")
{
    /// <exclude />
    public readonly int PostId = postId;
}
