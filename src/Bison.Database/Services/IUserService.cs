namespace Bison.Database.Services;

using System.Net.Mail;

using Bison.Models;

/// <summary>
/// Provides the base for a Service to handle Users.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Get the User with the given id.
    /// </summary>
    /// <param name="userId">The user's id.</param>
    /// <returns>The UserDTO of the User.</returns>
    public Task<UserDTO?> GetUserByIdAsync(string userId);
    /// <summary>
    /// Get the User with the given username.
    /// </summary>
    /// <param name="username">The user's username.</param>
    /// <returns>The UserDTO of the User.</returns>
    public Task<UserDTO?> GetUserByUserNameAsync(string username);
    /// <summary>
    /// Create a User with the given parameters. 
    /// </summary>
    /// <param name="username">The username of the User.</param>
    /// <param name="email">The email of the User.</param>
    /// <param name="name">The display name of the User.</param>
    /// <returns>The UserDTO of the created User.</returns>
    public Task<UserDTO> CreateUserAsync(string username, string email, string name);

    /// <summary>
    /// Get the data of a User.
    /// </summary>
    /// <param name="userId">The id of a User.</param>
    /// <returns>The UserDataDTO.</returns>
    public Task<UserDataDTO> GetUserDataAsync(string userId);
    /// <summary>
    /// Deletes a User's data.
    /// </summary>
    /// <param name="userId">The id of the user to be deleted.</param>
    /// <param name="keepPosts">Whether or not the User's posts' content should still be kept.</param>
    /// <returns>True, if the deletion was successful. False, otherwise.</returns>
    public Task<bool> DeleteUserDataAsync(string userId, bool keepPosts);

    /// <summary>
    /// Tests whether a given email is valid.
    /// </summary>
    /// <param name="email">The email to be checked.</param>
    /// <returns>True, if the email is valid. False, otherwise.</returns>
    public static bool IsValidEmail(string? email)
    {
        if (email is null) return false;
        var trimmed = email.Trim();
        try
        {
            var addr = new MailAddress(email);
            return addr.Address == trimmed;
        }
        catch
        {
            return false;
        }
    }
    /// <summary>
    /// Turn a User into a UserDTO.
    /// </summary>
    /// <param name="user">A User.</param>
    /// <returns>The UserDTO.</returns>
    public static UserDTO ToUserDTO(User user)
    {
        return new UserDTO(user.Id, user.Name, user.UserName);
    }

    /// <summary>
    /// Turn a UserDTO into a User.
    /// </summary>
    /// <param name="userDTO">A UserDTO.</param>
    /// <returns>The User.</returns>
    public Task<User?> ToUserAsync(UserDTO userDTO);
}

/// <summary>
/// Used to communicate a User to the webpage.
/// </summary>
/// <param name="Id">The id of the User.</param>
/// <param name="Name">The display name of the User.</param>
/// <param name="Username">The username of the User.</param>
public record UserDTO(string Id, string Name, string? Username);
/// <summary>
/// Used to communicate Post data to the webpage.
/// </summary>
/// <param name="Id">The id of the Post. The same as the ObservationId if the Post is an Observation.</param>
/// <param name="ObservationId">The id of the Observation the Post shares a page with.</param>
/// <param name="Type">The type of the Post.</param>
public record PostDataDTO(int Id, int ObservationId, string Type);
/// <summary>
/// Used to communicate User data to the webpage.
/// </summary>
/// <param name="Id">The id of the User.</param>
/// <param name="Name">The display name of the User.</param>
/// <param name="Username">The username of the User.</param>
/// <param name="GitHubConnection">Represents the User's gitHub connection.</param>
/// <param name="Email">The email of the User.</param>
/// <param name="PostIds">The Post data of all the Posts the User has made.</param>
public record UserDataDTO(string Id, string Name, string? Username, string? GitHubConnection, string? Email, IEnumerable<PostDataDTO> PostIds);
