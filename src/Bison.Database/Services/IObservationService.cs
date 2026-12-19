using Bison.Models;

namespace Bison.Database.Services;

/// <summary>
/// Provides the base for a Service to handle Observations.
/// </summary>
public interface IObservationService
{
    /// <summary>
    /// Get an Observation by its id.
    /// </summary>
    /// <param name="id">The id of the observation to be returned.</param>
    /// <returns>The Observation as an ObservationDTO.</returns>
    public Task<ObservationDTO?> GetObservationByIdAsync(int id);
    /// <returns></returns>
    /// <summary>
    /// Get a List of Observations made by the author with the provided id.
    /// </summary>
    /// <param name="userId">The id of the author of the Observation.</param>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>List of all Observations made by the author as ObservationDTOs.</returns>
    public Task<List<ObservationDTO>> GetObservationsByUserAsync(string userId, int? limit = null, int? skip = null);
    /// <summary>
    /// Get a List of ObservationDTOs based on the taxon they use.
    /// <br/> Grabs all Observations with the given taxon and all its sub-taxons.
    /// </summary>
    /// <param name="taxonId">The taxon the Observations should be filtered by.</param>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>List of ObservationDTOs with the given taxon and its sub-taxons.</returns>
    public Task<List<ObservationDTO>> GetObservationsByTaxonAsync(string taxonId, int? limit = null, int? skip = null);
    /// <summary>
    /// Gets every Observation.
    /// </summary>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>A List of every Observation made.</returns>
    public Task<List<ObservationDTO>> GetObservationsAsync(int? limit = null, int? skip = null);
    /// <summary>
    /// Creates an Observation with the given parameters.
    /// </summary>
    /// <param name="userId">The id of the Observation's author.</param>
    /// <param name="taxonId">The id of the taxon the observation identifies.</param>
    /// <param name="description">The text content of the observation.</param>
    /// <param name="picturePath">Where the observation's picture is stored in the database if applicable.</param>
    /// <param name="license">The license the author gave the picture. Must match null status of the picturePath.</param>
    /// <returns>An ObservationDTO of the created Observation.</returns>
    public Task<ObservationDTO> CreateObservationAsync(string userId, string taxonId, string description, string? picturePath = null, License? license = null);
    /// <summary>
    /// Edits an Observation by changing any of the given parameters.
    /// </summary>
    /// <param name="obsId">The id of the Observation to be edited.</param>
    /// <param name="newTaxonId">The new taxon. Must not be changed if null.</param>
    /// <param name="newDescription">The new description. Must not be changed if null.</param>
    /// <param name="newPicturePath">The new picturePath. Must not be changed if null.</param>
    /// <returns>The ObservationDTO of the edited Observation.</returns>
    public Task<ObservationDTO?> EditObservationAsync(int obsId, string? newTaxonId = null, string? newDescription = null, string? newPicturePath = null);
    /// <summary>
    /// Get all Comments and Proposals of an Observation.
    /// </summary>
    /// <param name="id">The id of the Observation.</param>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>A List of all Comments and Proposals belonging to the given Observation as SubPostDTOs.</returns>
    public Task<List<SubPostDTO>> GetSubPostsAsync(int id, int? limit = null, int? skip = null);

    /// <summary>
    /// Turn an Observation into an ObservationDTO.
    /// </summary>
    /// <param name="observation">An Observation.</param>
    /// <returns>The ObservationDTO.</returns>
    public static ObservationDTO ToObservationDTO(Observation observation)
    {
        return new ObservationDTO(
            observation.Id,
            observation.CreatedAt.ToString(IDatabaseRepository.DATE_FORMAT),
            observation.UpdatedAt.ToString(IDatabaseRepository.DATE_FORMAT),
            observation.CreatedAt < observation.UpdatedAt,
            IUserService.ToUserDTO(observation.Author),
            ITaxonService.ToTaxonDTO(observation.Taxon),
            observation.Text,
            observation.PicturePath,
            observation.License
        );
    }
    /// <summary>
    /// Turn a Comment or Proposal into a SubPostDTO.
    /// </summary>
    /// <param name="post">The SubPost. <br/>Must be a Comment or Proposal.</param>
    /// <returns>The SubPostDTO.</returns>
    /// <exception cref="ArgumentException">Throws when a non Comment or Proposal Post was given.</exception>
    public static SubPostDTO ToSubPostDTO(Post post)
    {
        if (post is Comment comment)
        {
            return new SubPostDTO(
                comment.Observation.Id,
                ICommentService.ToCommentDTO(comment),
                null
            );
        }
        else if (post is Proposal proposal)
        {
            return new SubPostDTO(
                proposal.Observation.Id,
                null,
                IProposalService.ToProposalDTO(proposal)
            );
        }
        throw new ArgumentException("Invalid SubPost given", nameof(post));
    }
    /// <summary>
    /// Turns an ObservationDTO into an Observation.
    /// </summary>
    /// <param name="observationDTO">An ObservationDTO.</param>
    /// <returns>The Observation.</returns>
    public Task<Observation?> ToObservationAsync(ObservationDTO observationDTO);
    /// <summary>
    /// Turns a SubPostDTO into a Comment or Proposal.
    /// </summary>
    /// <param name="subPostDTO">A SubPostDTO.</param>
    /// <returns>The Comment or Proposal.</returns>
    public Task<Post?> ToPostAsync(SubPostDTO subPostDTO);
}

/// <summary>
/// Used for communicating an Observation to the webpage.
/// </summary>
/// <param name="Id">The Observation's Id.</param>
/// <param name="CreatedAt">ISO 8601 datetime string representing when the Observation was created.</param>
/// <param name="UpdatedAt">ISO 8601 datetime string representing when the Observation was last changed.</param>
/// <param name="Edited">Whether the Observation has been edited.</param>
/// <param name="Author">The UserDTO of the User who created the Observation.</param>
/// <param name="Taxon">The Taxon identified in the Observation.</param>
/// <param name="Description">The text content of the Observation.</param>
/// <param name="PicturePath">Where the observation's picture is stored in the database if applicable.</param>
/// <param name="License">The license the author gave the picture. Must match null status of the picturePath.</param>
public record ObservationDTO(int Id, string CreatedAt, string UpdatedAt, bool Edited, UserDTO Author, TaxonDTO Taxon, string Description, string? PicturePath = null, License? License = null);

/// <summary>
/// Used for communicating a SubPost (Comment or Proposal) to the webpage.
/// <br/> Specifically for showing Comments and Proposals on an Observation in time order rather than separate.
/// <br/> Must only contain a Comment OR a Proposal, not both or neither.
/// </summary>
/// <param name="ObservationId">The Observation the sub-post was made on.</param>
/// <param name="CommentDTO">The CommentDTO.</param>
/// <param name="ProposalDTO">The ProposalDTO.</param>
public record SubPostDTO(int ObservationId, CommentDTO? CommentDTO, ProposalDTO? ProposalDTO);
