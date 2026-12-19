using Bison.Models;

namespace Bison.Database.Services;

/// <summary>
/// Service to handle Comments.
/// </summary>
public class CommentService(IDatabaseRepository databaseRepository) : ICommentService
{
    /// <summary>
    /// Used to store data in the database.
    /// </summary>
    private readonly IDatabaseRepository _repository = databaseRepository;


    /// <summary>
    /// Get all the Comments for an Observation.
    /// </summary>
    /// <param name="observationId">The id of the Observation.</param>
    /// <returns>List of CommentDTOs for the Observation.</returns>
    public async Task<List<CommentDTO>> GetCommentsByObservationIdAsync(int observationId, int? limit = null, int? skip = null)
    {
        return [..
            (await _repository.GetCommentsForObservation(observationId, limit, skip))
            .Select(ICommentService.ToCommentDTO)
        ];
    }
    /// <summary>
    /// Create a Comment with the given parameters.
    /// </summary>
    /// <param name="authorId">The id of the author of the Comment.</param>
    /// <param name="observationId">The id of the Observation the Comment is on.</param>
    /// <param name="comment">The text content of the Comment.</param>
    /// <returns>The CommentDTO of the created Comment.</returns>
    public async Task<CommentDTO> CreateCommentAsync(string authorId, int observationId, string comment)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(comment);
        var cmt = await _repository.CreateComment(authorId, observationId, comment);
        return ICommentService.ToCommentDTO(cmt);
    }
    /// <summary>
    /// Edit a Comment to have the given parameters.
    /// </summary>
    /// <param name="commentId">The id of the Comment to be edited.</param>
    /// <param name="newText">The new Text. Must not be changed if null.</param>
    /// <returns>The CommentDTO of the edited Comment.</returns>
    public async Task EditCommentAsync(int commentId, string? newText = null)
    {
        await _repository.EditComment(commentId, newText);
    }

    /// <summary>
    /// Turn a Comment into a CommentDTO.
    /// </summary>
    /// <param name="comment">A Comment.</param>
    /// <returns>The CommentDTO.</returns>
    public async Task<Comment?> ToCommentAsync(CommentDTO commentDTO)
    {
        var comments = await _repository.GetCommentsForObservation(commentDTO.ObservationId);
        foreach (var comment in comments)
        {
            if (comment.Id == commentDTO.Id)
            {
                return comment;
            }
        }
        return null;
    }
}
