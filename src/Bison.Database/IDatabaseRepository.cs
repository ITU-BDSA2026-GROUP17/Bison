using System.Globalization;

using Bison.Models;

namespace Bison.Database;

/// <summary>
/// Provides the base for a Service to handle Users.
/// </summary>
public interface IDatabaseRepository
{
    /// <summary>
    /// Format for all dates. Uses French because of the similarities to Danish but with a nicer structure.
    /// <br/> dd/MM/yyyy hh:mm (24 hrs)
    /// </summary>
    internal static readonly CultureInfo DATE_FORMAT = new("fr-FR");

    /// <summary>
    /// Get the Taxon that has the provided DWC id.
    /// </summary>
    /// <param name="taxonId">DWC id of the Taxon.</param>
    /// <returns>The Taxon.</returns>
    public Task<Taxon?> GetTaxonByDWCId(string taxonId);
    /// <summary>
    /// Get the Taxon that has the provided numeric id.
    /// </summary>
    /// <param name="taxonId">Numeric id of the Taxon (As assigned by our database).</param>
    /// <returns>The taxon.</returns>
    public Task<Taxon?> GetTaxonByNumericId(int taxonId);
    /// <summary>
    /// Get the Taxon with the provided plain or common name (vernacular name).
    /// </summary>
    /// <param name="vernacularName">The plain or common name of the Taxon.</param>
    /// <returns>The Taxon.</returns>
    public Task<Taxon?> GetTaxonByVernacularName(string vernacularName);
    /// <summary>
    /// Get all taxons.
    /// </summary>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>List of every Taxon.</returns>
    public Task<List<Taxon>> GetTaxons(int? limit = null, int? skip = null);

    /// <summary>
    /// Create a User with the given parameters. 
    /// </summary>
    /// <param name="username">The username of the user.</param>
    /// <param name="email">The email of the user.</param>
    /// <param name="name">The display name of the user.</param>
    /// <returns>The User.</returns>
    public Task<User> CreateUser(string username, string email, string name);
    /// <summary>
    /// Get the User with the given id.
    /// </summary>
    /// <param name="userId">The user's id.</param>
    /// <returns>The User.</returns>
    public Task<User?> GetUserById(string userId);
    /// <summary>
    /// Get the User with the given username.
    /// </summary>
    /// <param name="username">The user's username.</param>
    /// <returns>The User.</returns>
    public Task<User?> GetUserByUserName(string username);
    /// <summary>
    /// Get the data of a User.
    /// </summary>
    /// <param name="userId">The id of a User.</param>
    /// <returns>The User and all their Post data.</returns>
    public Task<(User, IEnumerable<PostData>)?> GetUserData(string userId);
    /// <summary>
    /// Deletes a User's data.
    /// </summary>
    /// <param name="userId">The id of the user to be deleted.</param>
    /// <param name="keepPosts">Whether or not the User's posts' content should still be kept.</param>
    /// <returns>True, if the deletion was successful. False, otherwise.</returns>
    public Task<bool> DeleteUserData(string userId, bool keepPosts);

    /// <summary>
    /// Get a post with the provided id.
    /// </summary>
    /// <param name="id">The id of the post.</param>
    /// <returns>The Post.</returns>
    public Task<Post?> GetPost(int id);

    /// <summary>
    /// Get an Observation by its id.
    /// </summary>
    /// <param name="id">The id of the Observation to be returned.</param>
    /// <returns>The Observation.</returns>
    public Task<Observation?> GetObservation(int id);
    /// <summary>
    /// Gets every Observation.
    /// </summary>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>A List of every Observation made.</returns>
    public Task<List<Observation>> GetObservations(int? limit = null, int? skip = null);
    /// <summary>
    /// Get a List of Observations based on the author's id.
    /// </summary>
    /// <param name="userId">The id of the author (User) of the Observation.</param>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>List of all Observations made by the author.</returns>
    public Task<List<Observation>> GetObservationsByUser(string userId, int? limit = null, int? skip = null);
    /// <summary>
    /// Creates an Observation with the given parameters.
    /// </summary>
    /// <param name="userId">The id of the Observation's author.</param>
    /// <param name="taxonId">The DWC id of the Taxon the Observation identifies.</param>
    /// <param name="observation">The text content of the Observation.</param>
    /// <param name="picturePath">Where the Observation's picture is stored in the database if applicable.</param>
    /// <param name="license">The license the author gave the picture. Must match null status of the picturePath.</param>
    /// <returns>The created Observation.</returns>
    public Task<Observation> CreateObservation(string userId, string taxonId, string observation, string? picturePath = null, License? license = null);
    /// <summary>
    /// Edits an Observation by changing any of the given parameters.
    /// </summary>
    /// <param name="obsId">The id of the Observation to be changed.</param>
    /// <param name="newTaxonId">The new taxon. Must not be changed if null.</param>
    /// <param name="newText">The new description. Must not be changed if null.</param>
    /// <param name="newPicturePath">The new picturePath. Must not be changed if null.</param>
    public Task EditObservation(int obsId, string? newTaxonId = null, string? newText = null, string? newPicturePath = null);

    /// <summary>
    /// Get all Comments and Proposals of an Observation.
    /// </summary>
    /// <param name="observationId">The id of the Observation.</param>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>A List of all Comments and Proposals belonging to the given Observation as Posts.</returns>
    public Task<List<Post>> GetSubPostsForObservation(int observationId, int? limit = null, int? skip = null);

    /// <summary>
    /// Get all the Comments for an Observation.
    /// </summary>
    /// <param name="observationId">The id of the Observation.</param>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>List of Comments for the Observation.</returns>
    public Task<List<Comment>> GetCommentsForObservation(int observationId, int? limit = null, int? skip = null);
    /// <summary>
    /// Create a Comment with the given parameters.
    /// </summary>
    /// <param name="authorId">The id of the author of the Comment.</param>
    /// <param name="observationId">The id of the Observation the Comment is on.</param>
    /// <param name="comment">The text content of the Comment.</param>
    /// <returns>The created Comment.</returns>
    public Task<Comment> CreateComment(string authorId, int observationId, string comment);
    /// <summary>
    /// Edit a Comment to have the given parameters.
    /// </summary>
    /// <param name="commentId">The id of the Comment to be edited.</param>
    /// <param name="newText">The new Text. Must not be changed if null.</param>
    public Task EditComment(int commentId, string? newText = null);

    /// <summary>
    /// Get all the Proposals for an Observation.
    /// </summary>
    /// <param name="observationId">The id of the Observation.</param>
    /// <param name="limit">The maximum number of results on a page.</param>
    /// <param name="skip">The number of results to ignore.</param>
    /// <returns>List of Proposals for the Observation.</returns>
    public Task<List<Proposal>> GetProposalsForObservation(int observationId, int? limit = null, int? skip = null);
    /// <summary>
    /// Create a Proposal with the given parameters.
    /// </summary>
    /// <param name="authorId">The id of the author of the Proposal.</param>
    /// <param name="observationId">The id of the Observation the Proposal is on.</param>
    /// <param name="taxonId">The id of the Taxon proposed.</param>
    /// <param name="text">The text content of the Proposal.</param>
    /// <returns>The created Proposal.</returns>
    public Task<Proposal> CreateProposal(string authorId, int observationId, string taxonId, string text);
    /// <summary>
    /// Edit a Proposal to have the given parameters.
    /// </summary>
    /// <param name="proposalId">The id of the Proposal to be edited.</param>
    /// <param name="newTaxonId">The id of the new Taxon. Must not be changed if null.</param>
    /// <param name="newText">The new Text. Must not be changed if null.</param>
    public Task EditProposal(int proposalId, string? newTaxonId = null, string? newText = null);
}

/// <summary>
/// Represents a specific Post subclass.
/// </summary>
public enum PostType
{
    /// <exclude/>
    Observation,
    /// <exclude/>
    Comment,
    /// <exclude/>
    Proposal
}

/// <summary>
/// The data of a Post.
/// </summary>
/// <param name="Id">The id of the Post. The same as the ObservationId if the Post is an Observation.</param>
/// <param name="ObservationId">The id of the Observation the Post is connected to.</param>
/// <param name="Type">Subclass type of the Post.</param>
public record PostData(int Id, int ObservationId, PostType Type);
