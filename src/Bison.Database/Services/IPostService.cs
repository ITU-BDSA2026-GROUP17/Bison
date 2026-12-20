namespace Bison.Database.Services;

using Bison.Models;

/// <summary>
/// Provides the base for a Service to handle Posts.
/// </summary>
public interface IPostService
{
    /// <summary>
    /// Get a Post with the provided id.
    /// </summary>
    /// <param name="id">The id of the Post.</param>
    /// <returns>The Post as a DTO.</returns>
    public Task<PostDTO?> GetPostAsync(int id);

    /// <summary>
    /// Turn a Post into a PostDTO.
    /// </summary>
    /// <param name="post">A Post.</param>
    /// <returns>The PostDTO of the given Post.</returns>
    /// <exception cref="ArgumentException">Throw when the Post is not an Observation, Comment, or Proposal.</exception>
    public static PostDTO ToPostDTO(Post post)
    {
        if (post is Observation observation)
        {
            return new PostDTO(
                IObservationService.ToObservationDTO(observation),
                null,
                null
            );
        }
        else if (post is Comment comment)
        {
            return new PostDTO(
                null,
                ICommentService.ToCommentDTO(comment),
                null
            );
        }
        else if (post is Proposal proposal)
        {
            return new PostDTO(
                null,
                null,
                IProposalService.ToProposalDTO(proposal)
            );
        }

        throw new ArgumentException("Unknown post type", nameof(post));
    }

    /// <summary>
    /// Turn a PostDTO into a Post.
    /// </summary>
    /// <param name="postDTO">A PostDTO.</param>
    /// <returns>The Post.</returns>
    public Task<Post?> ToPostAsync(PostDTO postDTO);
}
/// <summary>
/// Used for communicating a Post to the webpage.
/// <br/> May only be an Observation, Comment, or Proposal. May not be multiple.
/// </summary>
/// <param name="Observation"></param>
/// <param name="Comment"></param>
/// <param name="Proposal"></param>
public record PostDTO(ObservationDTO? Observation, CommentDTO? Comment, ProposalDTO? Proposal)
{
    /// <summary>
    /// The id of the Post.
    /// </summary>
    public int Id
    {
        get
        {
            if (Observation is ObservationDTO observation)
            {
                return observation.Id;
            }
            else if (Comment is CommentDTO comment)
            {
                return comment.Id;
            }
            else if (Proposal is ProposalDTO proposal)
            {
                return proposal.Id;
            }

            throw new ArgumentException("Unknown post type");
        }
    }
    /// <summary>
    /// The DTO of the User that made the Post.
    /// </summary>
    public UserDTO Author
    {
        get
        {
            if (Observation is ObservationDTO observation)
            {
                return observation.Author;
            }
            else if (Comment is CommentDTO comment)
            {
                return comment.Author;
            }
            else if (Proposal is ProposalDTO proposal)
            {
                return proposal.Author;
            }

            throw new ArgumentException("Unknown post type");
        }
    }
    /// <summary>
    /// The content of the Post.
    /// </summary>
    public string Text
    {
        get
        {
            if (Observation is ObservationDTO observation)
            {
                return observation.Description;
            }
            else if (Comment is CommentDTO comment)
            {
                return comment.Comment;
            }
            else if (Proposal is ProposalDTO proposal)
            {
                return proposal.Text;
            }

            throw new ArgumentException("Unknown post type");
        }
    }

    /// <summary>
    /// Whether the Post is an Observation, Comment, or Proposal.
    /// </summary>
    public string Type
    {
        get
        {
            if (Observation is not null)
            {
                return "Observation";
            }
            else if (Comment is not null)
            {
                return "Comment";
            }
            else if (Proposal is not null)
            {
                return "Proposal";
            }

            throw new ArgumentException("Unknown post type");
        }
    }
}
