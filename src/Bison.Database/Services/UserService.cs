using Bison.Database.Exceptions;
using Bison.Models;

using Microsoft.AspNetCore.Identity;

namespace Bison.Database.Services;

/// <summary>
/// Service to handle Users.
/// </summary>
public class UserService(IDatabaseRepository databaseRepository, UserManager<User>? userManager) : IUserService
{
    /// <summary>
    /// Used to store data in the database.
    /// </summary>
    private readonly IDatabaseRepository _repository = databaseRepository;
    /// <summary>
    /// Used to manage Users in this identity.
    /// </summary>
    private readonly UserManager<User>? _userManager = userManager;

    /// <summary>
    /// Get the User with the given id.
    /// </summary>
    /// <param name="userId">The user's id.</param>
    /// <returns>The UserDTO of the User.</returns>
    public async Task<UserDTO?> GetUserByIdAsync(string userId)
    {
        var user = await _repository.GetUserById(userId);
        return user is null ? null : IUserService.ToUserDTO(user);
    }
    /// <summary>
    /// Get the User with the given username.
    /// </summary>
    /// <param name="username">The user's username.</param>
    /// <returns>The UserDTO of the User.</returns>
    public async Task<UserDTO?> GetUserByUserNameAsync(string username)
    {
        var user = await _repository.GetUserByUserName(username);
        return user is null ? null : IUserService.ToUserDTO(user);
    }
    /// <summary>
    /// Create a User with the given parameters. 
    /// </summary>
    /// <param name="username">The username of the user.</param>
    /// <param name="email">The email of the user.</param>
    /// <param name="name">The display name of the user.</param>
    /// <returns>The UserDTO of the created Proposal.</returns>
    /// <summary>
    public async Task<UserDTO> CreateUserAsync(string username, string email, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (!IUserService.IsValidEmail(email))
            throw new ArgumentException("email is invalid", nameof(email));

        var user = await _repository.CreateUser(username, email, name);
        return IUserService.ToUserDTO(user);
    }
    /// <summary>
    /// Get the data of a User.
    /// </summary>
    /// <param name="userId">The id of a User.</param>
    /// <returns>The UserDataDTO.</returns>
    public async Task<UserDataDTO> GetUserDataAsync(string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        var data = await _repository.GetUserData(userId) ?? throw new UserDoesNotExistException(userId);
        var user = data.Item1;
        var posts = data.Item2;
        var logins = _userManager is not null ? await _userManager.GetLoginsAsync(user) : null;
        return new UserDataDTO(
            user.Id,
            user.Name,
            user.UserName,
            logins?.FirstOrDefault(l => l.LoginProvider == "GitHub")?.ProviderKey,
            user.Email,
            posts.Select(p => new PostDataDTO(
                p.Id,
                p.ObservationId,
                p.Type switch
                {
                    PostType.Observation => "Observation",
                    PostType.Comment => "Comment",
                    PostType.Proposal => "Proposal",
                    _ => "Unknown",
                })
            )
        );
    }
    /// <summary>
    /// Deletes a User's data.
    /// </summary>
    /// <param name="userId">The id of the user to be deleted.</param>
    /// <param name="keepPosts">Whether or not the User's posts' content should still be kept.</param>
    /// <returns>True if the deletion was successful.</returns>
    public async Task<bool> DeleteUserDataAsync(string userId, bool keepPosts)
    {
        return await _repository.DeleteUserData(userId, keepPosts);
    }

    /// <summary>
    /// Turn a UserDTO into a User.
    /// </summary>
    /// <param name="userDTO">A UserDTO.</param>
    /// <returns>The User.</returns>
    public async Task<User?> ToUserAsync(UserDTO userDTO)
    {
        return await _repository.GetUserByUserName(userDTO.Username ?? "");
    }
}
