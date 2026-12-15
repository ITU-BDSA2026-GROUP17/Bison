using System.Globalization;

using Bison.Models;

namespace Bison.Database;

public interface IDatabaseRepository
{
    //internal static readonly string DATE_FORMAT_STRING = "dd/MM/yyyy HH:mm:ss";
    internal static readonly CultureInfo DATE_FORMAT = new("fr-FR");

    public Task<Taxon?> GetTaxonByDWCId(string taxonId);
    public Task<Taxon?> GetTaxonByNumericId(int taxonId);
    public Task<Taxon?> GetTaxonByVernacularName(string vernacularName);
    public Task<List<Taxon>> GetTaxons(int? limit = null, int? skip = null);

    public Task<User> CreateUser(string username, string email, string name);
    public Task<User?> GetUserById(string userId);
    public Task<User?> GetUserByUserName(string name);
    public Task<(User, IEnumerable<PostData>)?> GetUserData(string userId);
    public Task<bool> DeleteUserData(string userId, bool keepPosts);

    public Task<Post?> GetPost(int id);

    public Task<Observation?> GetObservation(int id);
    public Task<List<Observation>> GetObservations(int? limit = null, int? skip = null);
    public Task<List<Observation>> GetObservationsByUser(string userId, int? limit = null, int? skip = null);
    public Task<Observation> CreateObservation(string userId, string taxonId, string observation, string? picturePath = null, License? license = null);
    public Task EditObservation(int obsId, string? newTaxonId = null, string? newText = null, string? newPicturePath = null);

    public Task<List<Post>> GetSubpostsForObservation(int id, int? limit = null, int? skip = null);

    public Task<List<Comment>> GetCommentsForObservation(int observationId, int? limit = null, int? skip = null);
    public Task<Comment> CreateComment(string authorId, int observationId, string comment);
    public Task EditComment(int commentId, string? newText = null);

    public Task<List<Proposal>> GetProposalsForObservation(int observationId, int? limit = null, int? skip = null);
    public Task<Proposal> CreateProposal(string authorId, int observationId, string taxonId, string text);
    public Task EditProposal(int proposalId, string? newTaxonId = null, string? newText = null);
}

public enum PostType
{
    Observation,
    Comment,
    Proposal
}

public record PostData(int Id, int ObservationId, PostType Type);
