using Bison.Database.Exceptions;
using Bison.Models;
using Bison.Verified.Services;

namespace Bison.Database.Services;

/// <summary>
/// Service to handle Observations.
/// </summary>
public class ObservationService(IDatabaseRepository databaseRepository) : IObservationService
{
    /// <summary>
    /// Used to store data in the database.
    /// </summary>
    private readonly IDatabaseRepository _repository = databaseRepository;

    /// <summary>
    /// Get an Observation by its id.
    /// </summary>
    /// <param name="id">The id of the observation to be returned.</param>
    /// <returns>The observation</returns>
    public async Task<ObservationDTO?> GetObservationByIdAsync(int id)
    {
        var obs = await _repository.GetObservation(id);
        return obs is null ? null : IObservationService.ToObservationDTO(obs);
    }
    /// <summary>
    /// Get a List of ObservationDTOs based on the author's id.
    /// </summary>
    /// <param name="userId">The id of the author of the Observation.</param>
    /// <returns>List of ObservationDTOs made by the author.</returns>
    public async Task<List<ObservationDTO>> GetObservationsByUserAsync(string userId, int? limit = null, int? skip = null)
    {
        return [.. (await _repository.GetObservationsByUser(userId, limit, skip))
            .Select(IObservationService.ToObservationDTO)
        ];
    }
    /// <summary>
    /// Get a List of ObservationDTOs based on the taxon they use.
    /// <br/> Grabs all Observations with the given taxon and all its sub-taxons.
    /// </summary>
    /// <param name="taxonId">The taxon the Observations should be filtered by.</param>
    /// <returns>List of ObservationDTOs with the given taxon and its sub-taxons.</returns>
    public async Task<List<ObservationDTO>> GetObservationsByTaxonAsync(string taxonId, int? limit = null, int? skip = null)
    {
        _ = await _repository.GetTaxons(); // load all taxons in memory (else ef core might show bad ones)
        var taxon = await _repository.GetTaxonByDWCId(taxonId) ?? await _repository.GetTaxonByVernacularName(taxonId) ?? throw new TaxonIdDoesNotExistException(taxonId);
        var filtered = FilterByService.FilterByTaxon(
            taxon,
            await _repository.GetObservations(limit, skip)
        );
        return [.. filtered.Select(IObservationService.ToObservationDTO)];
    }
    /// <summary>
    /// Gets every Observation.
    /// </summary>
    /// <returns>A List of every Observation made.</returns>
    public async Task<List<ObservationDTO>> GetObservationsAsync(int? limit = null, int? skip = null)
    {
        var obs = await _repository.GetObservations(limit, skip);
        return [.. obs.Select(IObservationService.ToObservationDTO)];
    }
    /// <summary>
    /// Creates an Observation with the given parameters.
    /// </summary>
    /// <param name="userId">The id of the Observation's author.</param>
    /// <param name="taxonId">The id of the taxon the observation identifies.</param>
    /// <param name="description">The text content of the observation.</param>
    /// <param name="picturePath">Where the observation's picture is stored in the database if applicable.</param>
    /// <param name="license">The license the author gave the picture. Must match null status of the picturePath.</param>
    /// <returns>An ObservationDTO of the created Observation.</returns>
    public async Task<ObservationDTO> CreateObservationAsync(string userId, string taxonId, string description, string? picturePath = null, License? license = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        var obs = await _repository.CreateObservation(userId, taxonId, description, picturePath, license);
        return IObservationService.ToObservationDTO(obs);
    }
    /// <summary>
    /// Edits an Observation by changing any of the given parameters.
    /// </summary>
    /// <param name="obsId">The id of the Observation to be edited.</param>
    /// <param name="newTaxonId">The new taxon. Must not be changed if null.</param>
    /// <param name="newDescription">The new description. Must not be changed if null.</param>
    /// <param name="newPicturePath">The new picturePath. Must not be changed if null.</param>
    /// <returns>The ObservationDTO of the edited Observation.</returns>
    public async Task<ObservationDTO?> EditObservationAsync(int obsId, string? newTaxonId = null, string? newDescription = null, string? newPicturePath = null)
    {
        await _repository.EditObservation(obsId, newTaxonId, newDescription, newPicturePath);
        return await GetObservationByIdAsync(obsId);
    }

    /// <summary>
    /// Get all Comments and Proposals of an Observation.
    /// </summary>
    /// <param name="id">The id of the Observation.</param>
    /// <returns>A List of all Comments and Proposals belonging to the given Observation.</returns>
    public async Task<List<SubPostDTO>> GetSubPostsAsync(int id, int? limit = null, int? skip = null)
    {
        var obs = await _repository.GetSubPostsForObservation(id, limit, skip);
        return [.. obs.Select(IObservationService.ToSubPostDTO)];
    }

    /// <summary>
    /// Turns an ObservationDTO into an Observation.
    /// </summary>
    /// <param name="observationDTO">An ObservationDTO.</param>
    /// <returns>The Observation.</returns>
    public async Task<Observation?> ToObservationAsync(ObservationDTO observationDTO)
    {
        return await _repository.GetObservation(observationDTO.Id);
    }
    /// <summary>
    /// Turns a SubPostDTO into a Comment or Proposal.
    /// </summary>
    /// <param name="subPostDTO">A SubPostDTO.</param>
    /// <returns>The Comment or Proposal.</returns>
    public async Task<Post?> ToPostAsync(SubPostDTO subPostDTO)
    {
        if (subPostDTO.CommentDTO is not null == subPostDTO.ProposalDTO is not null)
        {
            throw new ArgumentException("SubPostDTO contains either both or none of comment or proposal DTOs");
        }
        if (subPostDTO.CommentDTO is CommentDTO commentDTO)
        {
            return await new CommentService(_repository).ToCommentAsync(commentDTO);
        }
        else if (subPostDTO.ProposalDTO is ProposalDTO proposalDTO)
        {
            return await new ProposalService(_repository).ToProposalAsync(proposalDTO);
        }
        throw new ArgumentException("SubPostDTO contains neither comment nor proposal DTOs");
    }
}

