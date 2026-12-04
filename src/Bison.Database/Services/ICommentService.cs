namespace Bison.Database.Services;

using Bison.Models;

public interface ICommentService
{
    public Task<List<CommentDTO>> GetCommentsByObservationIdAsync(int observationId, int? limit = null, int? skip = null);
    public Task<CommentDTO> CreateCommentAsync(string authorId, int observationId, string comment);
    public Task EditCommentAsync(int commentId, string? newText = null);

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

    public Task<Comment?> ToCommentAsync(CommentDTO commentDTO);
}

public record CommentDTO(int Id, string CreatedAt, string UpdatedAt, bool Edited, int ObservationId, UserDTO Author, string Comment);
