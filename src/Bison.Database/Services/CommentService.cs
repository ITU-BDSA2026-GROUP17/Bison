using Bison.Models;

namespace Bison.Database.Services;

/// <summary>
/// Service to handle Comments.
/// </summary>
/// <param name="databaseRepository">The database this service should access.</param>
public class CommentService(IDatabaseRepository databaseRepository) : ICommentService
{
    /// <summary>
    /// Used to store data in the database.
    /// </summary>
    private readonly IDatabaseRepository _repository = databaseRepository;

    /// <inheritdoc/>
    public async Task<List<CommentDTO>> GetCommentsByObservationIdAsync(int observationId, int? limit = null, int? skip = null)
    {
        return [..
            (await _repository.GetCommentsForObservation(observationId, limit, skip))
            .Select(ICommentService.ToCommentDTO)
        ];
    }
    /// <inheritdoc/>
    public async Task<CommentDTO> CreateCommentAsync(string authorId, int observationId, string comment)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(comment);
        var cmt = await _repository.CreateComment(authorId, observationId, comment);
        return ICommentService.ToCommentDTO(cmt);
    }
    /// <inheritdoc/>
    public async Task EditCommentAsync(int commentId, string? newText = null)
    {
        await _repository.EditComment(commentId, newText);
    }

    /// <inheritdoc/>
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
