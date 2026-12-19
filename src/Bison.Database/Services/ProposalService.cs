using Bison.Models;

/// <summary>
/// Service to handle Proposals.
/// </summary>
namespace Bison.Database.Services;

public class ProposalService(IDatabaseRepository databaseRepository) : IProposalService
{
    /// <summary>
    /// Used to store data in the database.
    /// </summary>
    private readonly IDatabaseRepository _repository = databaseRepository;

    /// <summary>
    /// Get all the Proposals for an Observation.
    /// </summary>
    /// <param name="observationId">The id of the Observation.</param>
    /// <returns>List of ProposalDTOs for the Observation</returns>
    public async Task<List<ProposalDTO>> GetProposalsByObservationIdAsync(int observationId, int? limit = null, int? skip = null)
    {
        return [..
            (await _repository.GetProposalsForObservation(observationId, limit, skip))
            .Select(IProposalService.ToProposalDTO)
        ];
    }
    /// <summary>
    /// Create a Proposal with the given parameters.
    /// </summary>
    /// <param name="authorId">The id of the author of the Proposal.</param>
    /// <param name="observationId">The id of the Observation the Proposal is on.</param>
    /// <param name="taxonId">The id of the Taxon proposed.</param>
    /// <param name="text">The text content of the Proposal.</param>
    /// <returns>The ProposalDTO of the created Proposal.</returns>
    public async Task<ProposalDTO> CreateProposalAsync(string authorId, int observationId, string taxonId, string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        var ppl = await _repository.CreateProposal(authorId, observationId, taxonId, text);
        return IProposalService.ToProposalDTO(ppl);
    }
    /// <summary>
    /// Edit a Proposal to have the given parameters.
    /// </summary>
    /// <param name="proposalId">The id of the Proposal to be edited.</param>
    /// <param name="newTaxonId"><The new Taxon. Must not be changed if null./param>
    /// <param name="newText">The new Text. Must not be changed if null.</param>
    /// <returns></returns>
    public Task EditProposalAsync(int proposalId, string? newTaxonId = null, string? newText = null)
    {
        return _repository.EditProposal(proposalId, newTaxonId, newText);
    }

    /// <summary>
    /// Turn a ProposalDTO into a Proposal.
    /// </summary>
    /// <param name="proposalDTO">A ProposalDTO.</param>
    /// <returns>The Proposal.</returns>
    public async Task<Proposal?> ToProposalAsync(ProposalDTO proposalDTO)
    {
        var proposals = await _repository.GetProposalsForObservation(proposalDTO.ObservationId);
        foreach (var proposal in proposals)
        {
            if (proposal.Id == proposalDTO.Id)
            {
                return proposal;
            }
        }
        return null;
    }
}
