using Bison.Database.Exceptions;
using Bison.Models;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bison.Database;

/// <summary>
/// Handles interactions with the database.
/// </summary>
public class DatabaseRepository(
    BisonDbContext dbContext,
    IPictureRepository? pictureRepository = null,
    ILookupNormalizer? lookupNormalizer = null
) : IDatabaseRepository
{
    private readonly BisonDbContext _dbContext = dbContext;
    /// <summary>
    /// To handle pictures within the repository.
    /// </summary>
    private readonly IPictureRepository? _pictureRepository = pictureRepository;
    private readonly ILookupNormalizer? _lookupNormalizer = lookupNormalizer;

    /// <summary>
    /// Get all taxons.
    /// </summary>
    /// <returns>List of the TaxonDTOs of every Taxon.</returns>
    public async Task<List<Taxon>> GetTaxons(int? limit = null, int? skip = null)
    {
        IQueryable<Taxon> query = _dbContext.Taxons
            .OrderBy(t => t.Id);
        if (skip is int skipAmount)
        {
            query = query.Skip(skipAmount);
        }
        if (limit is int limitAmount)
        {
            query = query.Take(limitAmount);
        }
        return await query.ToListAsync();
    }
    /// <summary>
    /// Get the Taxon that has the provided DWC id.
    /// </summary>
    /// <param name="taxonId">DWC id of the Taxon.</param>
    /// <returns>The Taxon.</returns>
    public async Task<Taxon?> GetTaxonByDWCId(string taxonId)
    {
        return await _dbContext.Taxons
            .Where(t => t.DWC_TaxonId == taxonId)
            .FirstOrDefaultAsync();
    }
    /// <summary>
    /// Get the Taxon with the provided plain or common name.
    /// </summary>
    /// <param name="vernacularName">The plain or common name of the Taxon.</param>
    /// <returns>The Taxon.</returns>
    public async Task<Taxon?> GetTaxonByVernacularName(string vernacularName)
    {
        return await _dbContext.Taxons
            .Where(t => t.VernacularName != null && t.VernacularName == vernacularName)
            .FirstOrDefaultAsync();
    }
    /// <summary>
    /// Get the Taxon that has the provided numeric id.
    /// </summary>
    /// <param name="taxonId">Numeric id of the Taxon (As assigned by our database).</param>
    /// <returns>The Taxon.</returns>
    public async Task<Taxon?> GetTaxonByNumericId(int taxonId)
    {
        return await _dbContext.Taxons.FindAsync(taxonId);
    }

    /// <summary>
    /// Create a User with the given parameters. 
    /// </summary>
    /// <param name="username">The username of the user.</param>
    /// <param name="email">The email of the user.</param>
    /// <param name="name">The display name of the user.</param>
    /// <returns>The User.</returns>
    public async Task<User> CreateUser(string username, string email, string name)
    {
        var res = _dbContext.Users.Add(new User(username, email, name));
        _ = await _dbContext.SaveChangesAsync();
        return res.Entity;
    }
    /// <summary>
    /// Get the User with the given id.
    /// </summary>
    /// <param name="userId">The user's id.</param>
    /// <returns>The User.</returns>
    public async Task<User?> GetUserById(string userId)
    {
        return await _dbContext.Users.FindAsync(userId);
    }
    /// <summary>
    /// Get the User with the given username.
    /// </summary>
    /// <param name="username">The user's username.</param>
    /// <returns>The User.</returns>
    public async Task<User?> GetUserByUserName(string username)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.UserName == username);
    }
    /// <summary>
    /// Get the data of a User.
    /// </summary>
    /// <param name="userId">The id of a User.</param>
    /// <returns>The User and all their Post data.</returns>
    public async Task<(User, IEnumerable<PostData>)?> GetUserData(string userId)
    {
        return await GetUserById(userId) is User user
            ? (
                user,
                await _dbContext.Posts.Where(
                    p => p.Author.Id == userId
                ).Select(
                    p => p is Observation
                        ? new PostData(p.Id, p.Id, PostType.Observation)
                        : p is Comment
                            ? new PostData(p.Id, ((Comment)p).Observation.Id, PostType.Comment)
                            : new PostData(p.Id, ((Proposal)p).Observation.Id, PostType.Proposal)
                ).ToListAsync()
            )
            : null;
    }
    /// <summary>
    /// Deletes a User's data.
    /// </summary>
    /// <param name="userId">The id of the user to be deleted.</param>
    /// <param name="keepPosts">Whether or not the User's posts' content should still be kept.</param>
    /// <returns>True if the deletion was successful.</returns>
    public async Task<bool> DeleteUserData(string userId, bool keepPosts)
    {
        var user = await GetUserById(userId);
        if (user is null) return false;

        try
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            _dbContext.UserLogins.RemoveRange(await _dbContext.UserLogins
                .Where(l => l.UserId == userId)
                .ToListAsync()
            );
            _dbContext.UserClaims.RemoveRange(await _dbContext.UserClaims
                .Where(u => u.UserId == userId)
                .ToListAsync()
            );

            user.Name = "[DELETED]";
            user.UserName = user.Id;
            user.NormalizedUserName = _lookupNormalizer!.NormalizeName(user.Id);
            user.Email = user.Id + "-deleted@example.com";
            user.NormalizedEmail = _lookupNormalizer!.NormalizeEmail(user.Id + "-deleted@example.com");
            user.EmailConfirmed = false;
            user.LockoutEnabled = true;

            if (!keepPosts)
            {
                await DeletePosts(userId);
            }

            _ = await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine(e.StackTrace);
            return false;
        }
    }

    /// <summary>
    /// Delete all the Posts of a User.
    /// </summary>
    /// <param name="userId">The id of the User to delete the Posts of.</param>
    private async Task DeletePosts(string userId)
    {
        var topTaxon = await _dbContext.Taxons.Where(t => t.Parent == null)
            .OrderBy(t => t.DWC_TaxonId)
            .Take(1)
            .SingleAsync();

        foreach (var post in await _dbContext.Posts
            .Where(p => p.Author.Id == userId)
            .ToListAsync()
        )
        {
            post.Text = "[DELETED]";
            if (post is Observation obs)
            {
                obs.Taxon = topTaxon;
                obs.License = null;

                if (obs.PicturePath is string path)
                {
                    if (_pictureRepository is not null)
                    {
                        _ = _pictureRepository.DeletePhoto(path);
                        obs.PicturePath = null;
                    }
                    else Console.WriteLine("[WARNING] Please note that DatabaseRepository does not have IPictureRepository, so pictures cannot be deleted!!");
                }
            }
            else if (post is Proposal ppl)
            {
                ppl.Taxon = topTaxon;
            }
        }
    }

    /// <summary>
    /// Get a post with the provided id.
    /// </summary>
    /// <param name="id">The id of the post.</param>
    /// <returns>The Post.</returns>
    public async Task<Post?> GetPost(int id)
    {
        return await _dbContext.Posts
            .Include("Observation")
            .Include("Taxon")
            .Where(p => p.Id == id)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// Get an Observation by its id.
    /// </summary>
    /// <param name="id">The id of the observation to be returned.</param>
    /// <returns>The Observation.</returns>
    public async Task<Observation?> GetObservation(int id)
    {
        return await _dbContext.Posts
            .Include("Taxon")
            .Where(p => p.Id == id)
            .FirstOrDefaultAsync() is Observation obs ? obs : null;
    }

    /// <summary>
    /// Edits an Observation by changing any of the given parameters.
    /// </summary>
    /// <param name="obsId">The id of the Observation to be changed.</param>
    /// <param name="newTaxonId">The new taxon. Must not be changed if null.</param>
    /// <param name="newText">The new description. Must not be changed if null.</param>
    /// <param name="newPicturePath">The new picturePath. Must not be changed if null.</param>
    /// <exception cref="ObservationDoesNotExistException">Thrown when the Observation to be edited does not exist.</exception>
    public async Task EditObservation(int obsId, string? newTaxonId = null, string? newText = null, string? newPicturePath = null)
    {
        var obs = await GetObservation(obsId) ?? throw new ObservationDoesNotExistException(obsId); // observation does not exist

        if (newTaxonId != null)
        {
            var newTaxon = await GetTaxonByDWCId(newTaxonId);
            if (newTaxon != null)
            {
                obs.Taxon = newTaxon;
            }
        }
        if (newText != null)
        {
            obs.Text = newText;
        }
        if (newPicturePath != null)
        {
            obs.PicturePath = newPicturePath.Length == 0 ? null : newPicturePath;
        }
        _ = await _dbContext.SaveChangesAsync();
    }
    /// <summary>
    /// Gets every Observation.
    /// </summary>
    /// <returns>A List of every Observation made.</returns>
    public async Task<List<Observation>> GetObservations(int? limit = null, int? skip = null)
    {
        IQueryable<Observation> query = _dbContext.Posts
            .Include("Taxon")
            .Where(p => p is Observation)
            .Select(p => (Observation)p)
            .OrderByDescending(obs => obs.Id);
        if (skip is int skipAmount)
        {
            query = query.Skip(skipAmount);
        }
        if (limit is int limitAmount)
        {
            query = query.Take(limitAmount);
        }
        return await query.ToListAsync();
    }
    /// <summary>
    /// Get a List of Observations based on the author's id.
    /// </summary>
    /// <param name="userId">The id of the author (User) of the Observation.</param>
    /// <returns>List of all Observations made by the author.</returns>
    public async Task<List<Observation>> GetObservationsByUser(string userId, int? limit = null, int? skip = null)
    {
        IQueryable<Observation> query = _dbContext.Posts
            .Include("Taxon")
            .Where(p => p is Observation)
            .Select(p => (Observation)p)
            .Where(obs => obs.Author.Id == userId)
            .OrderByDescending(obs => obs.Id);
        if (skip is int skipAmount)
        {
            query = query.Skip(skipAmount);
        }
        if (limit is int limitAmount)
        {
            query = query.Take(limitAmount);
        }
        return await query.ToListAsync();
    }
    /// <summary>
    /// Creates an Observation with the given parameters.
    /// </summary>
    /// <param name="userId">The id of the Observation's author.</param>
    /// <param name="taxonId">The DWC id of the taxon the observation identifies.</param>
    /// <param name="observation">The text content of the observation.</param>
    /// <param name="picturePath">Where the observation's picture is stored in the database if applicable.</param>
    /// <param name="license">The license the author gave the picture. Must match null status of the picturePath.</param>
    /// <returns>The created Observation.</returns>
    /// <exception cref="UserDoesNotExistException">Thrown when the User id provided does not match an existing User.</exception>
    /// <exception cref="TaxonIdDoesNotExistException">Thrown when the DWC id provided does not match an existing Taxon.</exception>
    public async Task<Observation> CreateObservation(string userId, string taxonId, string observation, string? picturePath = null, License? license = null)
    {
        var author = await _dbContext.Users.FindAsync(userId)
            ?? throw new UserDoesNotExistException(userId);
        var taxon = await GetTaxonByDWCId(taxonId) ?? throw new TaxonIdDoesNotExistException(taxonId);

        var res = _dbContext.Posts.Add(new Observation()
        {
            Author = author,
            Text = observation,
            Taxon = taxon,
            PicturePath = picturePath,
            License = license
        });
        _ = await _dbContext.SaveChangesAsync();
        return (Observation)res.Entity;
    }

    /// <summary>
    /// Get all Comments and Proposals of an Observation.
    /// </summary>
    /// <param name="observationId">The id of the Observation.</param>
    /// <returns>A List of all Comments and Proposals belonging to the given Observation as Posts.</returns>
    public async Task<List<Post>> GetSubPostsForObservation(int observationId, int? limit = null, int? skip = null)
    {
        IQueryable<Post> query = _dbContext.Posts
            .Include("Observation")
            .Include("Taxon")
            .Where(p =>
                (p is Comment && ((Comment)p).Observation.Id == observationId) ||
                (p is Proposal && ((Proposal)p).Observation.Id == observationId)
            )
            .OrderBy(p => p.Id);
        if (skip is int skipAmount)
        {
            query = query.Skip(skipAmount);
        }
        if (limit is int limitAmount)
        {
            query = query.Take(limitAmount);
        }
        return await query.ToListAsync();
    }

    /// <summary>
    /// Get all the Comments for an Observation.
    /// </summary>
    /// <param name="observationId">The id of the Observation.</param>
    /// <returns>List of Comments for the Observation.</returns>
    public async Task<List<Comment>> GetCommentsForObservation(int observationId, int? limit = null, int? skip = null)
    {
        IQueryable<Comment> query = _dbContext.Posts
            .Include("Observation")
            .Where(p => p is Comment)
            .Select(p => (Comment)p)
            .Where(cmt => cmt.Observation.Id == observationId)
            .OrderByDescending(cmt => cmt.Id);
        if (skip is int skipAmount)
        {
            query = query.Skip(skipAmount);
        }
        if (limit is int limitAmount)
        {
            query = query.Take(limitAmount);
        }
        return await query.ToListAsync();
    }
    /// <summary>
    /// Create a Comment with the given parameters.
    /// </summary>
    /// <param name="authorId">The id of the author of the Comment.</param>
    /// <param name="observationId">The id of the Observation the Comment is on.</param>
    /// <param name="comment">The text content of the Comment.</param>
    /// <returns>The created Comment.</returns>
    /// <exception cref="UserDoesNotExistException">Thrown when the User id provided does not match an existing User.</exception>
    /// <exception cref="ObservationDoesNotExistException">Thrown when the Observation id provided does not match an existing Observation.</exception>
    public async Task<Comment> CreateComment(string authorId, int observationId, string comment)
    {
        var author = await _dbContext.Users.FindAsync(authorId)
            ?? throw new UserDoesNotExistException(authorId);
        var observation = await _dbContext.Posts
            .Where(p => p is Observation && p.Id == observationId)
            .Select(p => (Observation)p)
            .FirstOrDefaultAsync()
            ?? throw new ObservationDoesNotExistException(observationId);

        var res = _dbContext.Posts.Add(new Comment()
        {
            Author = author,
            Observation = observation,
            Text = comment
        });
        _ = await _dbContext.SaveChangesAsync();
        return (Comment)res.Entity;
    }
    /// <summary>
    /// Edit a Comment to have the given parameters.
    /// </summary>
    /// <param name="commentId">The id of the Comment to be edited.</param>
    /// <param name="newText">The new Text. Must not be changed if null.</param>
    /// <exception cref="PostDoesNotExistException">Thrown when the Comment id provided does not match an existing Post or Comment.</exception>
    public async Task EditComment(int commentId, string? newText = null)
    {
        var post = await GetPost(commentId) ?? throw new PostDoesNotExistException(commentId);
        if (post is not Comment com) throw new PostDoesNotExistException(commentId);

        if (newText != null)
        {
            com.Text = newText;
        }
        _ = await _dbContext.SaveChangesAsync();
    }

    /// <summary>
    /// Get all the Proposals for an Observation.
    /// </summary>
    /// <param name="observationId">The id of the Observation.</param>
    /// <returns>List of Proposals for the Observation.</returns>
    public async Task<List<Proposal>> GetProposalsForObservation(int observationId, int? limit = null, int? skip = null)
    {
        IQueryable<Proposal> query = _dbContext.Posts
            .Include("Taxon")
            .Include("Observation")
            .Where(p => p is Proposal)
            .Select(p => (Proposal)p)
            .Where(ppl => ppl.Observation.Id == observationId)
            .OrderByDescending(ppl => ppl.Id);
        if (skip is int skipAmount)
        {
            query = query.Skip(skipAmount);
        }
        if (limit is int limitAmount)
        {
            query = query.Take(limitAmount);
        }
        return await query.ToListAsync();
    }
    /// <summary>
    /// Create a Proposal with the given parameters.
    /// </summary>
    /// <param name="authorId">The id of the author of the Proposal.</param>
    /// <param name="observationId">The id of the Observation the Proposal is on.</param>
    /// <param name="taxonId">The DWC id of the Taxon proposed.</param>
    /// <param name="text">The text content of the Proposal.</param>
    /// <returns>The created Proposal.</returns>
    /// <exception cref="UserDoesNotExistException">Thrown when the User id provided does not match an existing User.</exception>
    /// <exception cref="ObservationDoesNotExistException">Thrown when the Observation id provided does not match an existing Observation.</exception>
    /// <exception cref="TaxonIdDoesNotExistException">Thrown when the DWC id provided does not match an existing Taxon.</exception>
    public async Task<Proposal> CreateProposal(string authorId, int observationId, string taxonId, string text)
    {
        var author = await _dbContext.Users.FindAsync(authorId)
            ?? throw new UserDoesNotExistException(authorId);
        var observation = await _dbContext.Posts
            .Where(p => p is Observation && p.Id == observationId)
            .Select(p => (Observation)p)
            .FirstOrDefaultAsync()
            ?? throw new ObservationDoesNotExistException(observationId);
        var taxon = await GetTaxonByDWCId(taxonId) ?? throw new TaxonIdDoesNotExistException(taxonId);

        var res = _dbContext.Posts.Add(new Proposal()
        {
            Author = author,
            Observation = observation,
            Taxon = taxon,
            Text = text,
        });
        _ = await _dbContext.SaveChangesAsync();
        return (Proposal)res.Entity;
    }
    /// <summary>
    /// Edit a Proposal to have the given parameters.
    /// </summary>
    /// <param name="proposalId">The id of the Proposal to be edited.</param>
    /// <param name="newTaxonId">The DWC id of the new Taxon. Must not be changed if null.</param>
    /// <param name="newText">The new Text. Must not be changed if null.</param>
    /// <returns></returns>
    /// <exception cref="PostDoesNotExistException"></exception>
    public async Task EditProposal(int proposalId, string? newTaxonId = null, string? newText = null)
    {
        var post = await GetPost(proposalId) ?? throw new PostDoesNotExistException(proposalId);
        if (post is not Proposal ppl) throw new PostDoesNotExistException(proposalId);

        if (newTaxonId != null)
        {
            var newTaxon = await GetTaxonByDWCId(newTaxonId);
            if (newTaxon != null)
            {
                ppl.Taxon = newTaxon;
            }
        }
        if (newText != null)
        {
            ppl.Text = newText;
        }
        _ = await _dbContext.SaveChangesAsync();
    }
}
