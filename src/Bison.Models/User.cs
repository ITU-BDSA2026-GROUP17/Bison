using System.Diagnostics.CodeAnalysis;

using Microsoft.AspNetCore.Identity;

namespace Bison.Models;

/// <summary>
/// A representative of a person using our service. Has the following attributes:
/// <br/> UserName, Email, Name, and Posts.
/// </summary>
public sealed class User : IdentityUser
{
    /// <summary>
    /// The User's display name.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// The posts this user has made.
    /// </summary>
    public List<Post> Posts { get; set; } = [];

    /// <summary>
    /// Initialize a User with a unique Id and SecurityStamp and no other attributes.
    /// </summary>
    public User() : base()
    {
    }

    /// <summary>
    /// Initialize a User with a unique Id and SecurityStamp and parameters.
    /// </summary>
    /// <param name="username">The User's username used for logging in.</param>
    /// <param name="email">The User's email.</param>
    /// <param name="name">The User's display name.</param>
    [SetsRequiredMembers]
    public User(string username, string email, string name) : base()
    {
        UserName = username;
        Email = email;

        Name = name;
    }
}
