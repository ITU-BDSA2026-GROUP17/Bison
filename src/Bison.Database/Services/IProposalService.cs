using Bison.Models;

namespace Bison.Database.Services;

public interface IProposalService
{
    public Task<List<ProposalDTO>> GetProposalsByObservationIdAsync(int observationId, int? limit = null, int? skip = null);
    public Task<ProposalDTO> CreateProposalAsync(string authorId, int observationId, string taxonId, string text);
    public Task EditProposalAsync(int proposalId, string? newTaxonId = null, string? newText = null);

    public static ProposalDTO ToProposalDTO(Proposal proposal)
    {
        return new ProposalDTO(
            proposal.Id,
            proposal.CreatedAt.ToString(IDatabaseRepository.DATE_FORMAT),
            proposal.UpdatedAt.ToString(IDatabaseRepository.DATE_FORMAT),
            proposal.CreatedAt < proposal.UpdatedAt,
            proposal.Observation.Id,
            IUserService.ToUserDTO(proposal.Author),
            ITaxonService.ToTaxonDTO(proposal.Taxon),
            proposal.Text
        );
    }

    public Task<Proposal?> ToProposalAsync(ProposalDTO proposalDTO);
}

public record ProposalDTO(int Id, string CreatedAt, string UpdatedAt, bool Edited, int ObservationId, UserDTO Author, TaxonDTO Taxon, string Text);
