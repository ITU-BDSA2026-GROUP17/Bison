using Bison.Models;

namespace Bison.Database.Services;

/// <summary>
/// Provides the base for a Service to handle Proposals.
/// </summary>
public interface IProposalService
{
    /// <summary>
    /// Get all the Proposals for an Observation.
    /// </summary>
    /// <param name="observationId">The id of the Observation.</param>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>List of Proposals for the Observation as ProposalDTOs.</returns>
    public Task<List<ProposalDTO>> GetProposalsByObservationIdAsync(int observationId, int? limit = null, int? skip = null);
    /// <summary>
    /// Create a Proposal with the given parameters.
    /// </summary>
    /// <param name="authorId">The id of the author of the Proposal.</param>
    /// <param name="observationId">The id of the Observation the Proposal is on.</param>
    /// <param name="taxonId">The id of the Taxon proposed.</param>
    /// <param name="text">The text content of the Proposal.</param>
    /// <returns>The ProposalDTO of the created Proposal.</returns>
    public Task<ProposalDTO> CreateProposalAsync(string authorId, int observationId, string taxonId, string text);
    /// <summary>
    /// Edit a Proposal to have the given parameters.
    /// </summary>
    /// <param name="proposalId">The id of the Proposal to be edited.</param>
    /// <param name="newTaxonId">The new Taxon. Must not be changed if null.</param>
    /// <param name="newText">The new Text. Must not be changed if null.</param>
    /// <returns></returns>
    public Task EditProposalAsync(int proposalId, string? newTaxonId = null, string? newText = null);

    /// <summary>
    /// Turn a Proposal into a ProposalDTO.
    /// </summary>
    /// <param name="proposal">A Proposal.</param>
    /// <returns>The ProposalDTO.</returns>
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

    /// <summary>
    /// Turn a ProposalDTO into a Proposal.
    /// </summary>
    /// <param name="proposalDTO">A ProposalDTO.</param>
    /// <returns>The Proposal.</returns>
    public Task<Proposal?> ToProposalAsync(ProposalDTO proposalDTO);
}

/// <summary>
/// Used to communicate a Proposal to the webpage.
/// </summary>
/// <param name="Id">The Proposal's id.</param>
/// <param name="CreatedAt">ISO 8601 datetime string representing when the Proposal was created.</param>
/// <param name="UpdatedAt">ISO 8601 datetime string representing when the Proposal was last changed.</param>
/// <param name="Edited">Whether the Proposal has been edited.</param>
/// <param name="ObservationId">The id of the Observation the Proposal was written on.</param>
/// <param name="Author">The UserDTO of the User who created the Proposal.</param>
/// <param name="Taxon">The TaxonDTO of the Taxon identified in the Proposal.</param>
/// <param name="Text">The text content of the Proposal.</param>
public record ProposalDTO(int Id, string CreatedAt, string UpdatedAt, bool Edited, int ObservationId, UserDTO Author, TaxonDTO Taxon, string Text);
