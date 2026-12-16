using Bison.Database.Exceptions;
using Bison.Models;

using Microsoft.AspNetCore.Identity;

namespace Bison.Database.Services;

public class UserService(IDatabaseRepository databaseRepository, UserManager<User>? userManager) : IUserService
{
    private readonly IDatabaseRepository _repository = databaseRepository;
    private readonly UserManager<User>? _userManager = userManager;

    public async Task<UserDTO?> GetUserByIdAsync(string userId)
    {
        var user = await _repository.GetUserById(userId);
        return user is null ? null : IUserService.ToUserDTO(user);
    }
    public async Task<UserDTO?> GetUserByUserNameAsync(string username)
    {
        var user = await _repository.GetUserByUserName(username);
        return user is null ? null : IUserService.ToUserDTO(user);
    }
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
    public async Task<bool> DeleteUserDataAsync(string userId, bool keepPosts)
    {
        return await _repository.DeleteUserData(userId, keepPosts);
    }

    public async Task<User?> ToUserAsync(UserDTO userDTO)
    {
        return await _repository.GetUserByUserName(userDTO.Username ?? "");
    }
}
