namespace Bison.Database.Exceptions;

/// <summary>
/// Represents that there is no User with the given id.
/// </summary>
/// <param name="userId">The id which does not belong to a User.</param>
public class UserDoesNotExistException(string userId) : Exception($"User with ID {userId} does not exist")
{
    /// <exclude />
    public readonly string UserId = userId;
}
