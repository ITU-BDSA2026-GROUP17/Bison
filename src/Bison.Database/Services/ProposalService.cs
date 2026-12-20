using Bison.Models;

namespace Bison.Database.Services;

/// <summary>
/// Service to handle Proposals.
/// </summary>
/// <param name="databaseRepository">The picture database this service should access.</param>
public class ProposalService(IDatabaseRepository databaseRepository) : IProposalService
{
    /// <summary>
    /// Used to store data in the database.
    /// </summary>
    private readonly IDatabaseRepository _repository = databaseRepository;

    /// <inheritdoc/>
    public async Task<List<ProposalDTO>> GetProposalsByObservationIdAsync(int observationId, int? limit = null, int? skip = null)
    {
        return [..
            (await _repository.GetProposalsForObservation(observationId, limit, skip))
            .Select(IProposalService.ToProposalDTO)
        ];
    }
    /// <inheritdoc/>
    public async Task<ProposalDTO> CreateProposalAsync(string authorId, int observationId, string taxonId, string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        var ppl = await _repository.CreateProposal(authorId, observationId, taxonId, text);
        return IProposalService.ToProposalDTO(ppl);
    }
    /// <inheritdoc/>
    public Task EditProposalAsync(int proposalId, string? newTaxonId = null, string? newText = null)
    {
        return _repository.EditProposal(proposalId, newTaxonId, newText);
    }

    /// <inheritdoc/>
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
