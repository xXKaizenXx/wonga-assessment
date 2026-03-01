using WongaAssessment.Core.Entities;

namespace WongaAssessment.Core.Interfaces;

/// <summary>
/// User data access. Controllers use this interface so we can mock it in tests.
/// </summary>
public interface IUserRepository
{
    /// <summary>Creates a new user.</summary>
    Task<User> CreateAsync(User user);

    /// <summary>Finds a user by email. Used for login.</summary>
    Task<User?> GetByEmailAsync(string email);

    /// <summary>Gets a user by id. Used for /users/me.</summary>
    Task<User?> GetByIdAsync(Guid id);
}
