namespace Bison.Database.Services;

using Bison.Models;

/// <summary>
/// Provides the base for a Service to handle Comments.
/// </summary>
public interface ICommentService
{
    /// <summary>
    /// Get all the Comments for an Observation.
    /// </summary>
    /// <param name="observationId">The id of the Observation.</param>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>List of CommentDTOs for the Observation.</returns>
    public Task<List<CommentDTO>> GetCommentsByObservationIdAsync(int observationId, int? limit = null, int? skip = null);
    /// <summary>
    /// Create a Comment with the given parameters.
    /// </summary>
    /// <param name="authorId">The id of the author of the Comment.</param>
    /// <param name="observationId">The id of the Observation the Comment is on.</param>
    /// <param name="comment">The text content of the Comment.</param>
    /// <returns>The CommentDTO of the created Comment.</returns>
    public Task<CommentDTO> CreateCommentAsync(string authorId, int observationId, string comment);
    /// <summary>
    /// Edit a Comment to have the given parameters.
    /// </summary>
    /// <param name="commentId">The id of the Comment to be edited.</param>
    /// <param name="newText">The new Text. Must not be changed if null.</param>
    /// <returns>The CommentDTO of the edited Comment.</returns>
    public Task EditCommentAsync(int commentId, string? newText = null);

    /// <summary>
    /// Turn a Comment into a CommentDTO.
    /// </summary>
    /// <param name="comment">A Comment.</param>
    /// <returns>The CommentDTO.</returns>
    public static CommentDTO ToCommentDTO(Comment comment)
    {
        return new CommentDTO(
            comment.Id,
            comment.CreatedAt.ToString(IDatabaseRepository.DATE_FORMAT),
            comment.UpdatedAt.ToString(IDatabaseRepository.DATE_FORMAT),
            comment.CreatedAt < comment.UpdatedAt,
            comment.Observation.Id,
            IUserService.ToUserDTO(comment.Author),
            comment.Text
        );
    }
    /// <summary>
    /// Turn a CommentDTO in to a Comment.
    /// </summary>
    /// <param name="commentDTO">A CommentDTO.</param>
    /// <returns>The Comment.</returns>
    public Task<Comment?> ToCommentAsync(CommentDTO commentDTO);
}

/// <summary>
/// Used to communicate a Comment to the webpage.
/// </summary>
/// <param name="Id">The Comment's id.</param>
/// <param name="CreatedAt">ISO 8601 datetime string representing when the Comment was created.</param>
/// <param name="UpdatedAt">ISO 8601 datetime string representing when the Comment was last changed.</param>
/// <param name="Edited">Whether the Comment has been edited.</param>
/// <param name="ObservationId">The id of the Observation the Comment was written on.</param>
/// <param name="Author">The UserDTO of the User who created the Comment.</param>
/// <param name="Comment">The text content of the Comment.</param>
public record CommentDTO(int Id, string CreatedAt, string UpdatedAt, bool Edited, int ObservationId, UserDTO Author, string Comment);
