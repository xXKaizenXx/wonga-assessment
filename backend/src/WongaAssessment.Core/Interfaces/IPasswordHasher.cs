namespace WongaAssessment.Core.Interfaces;

/// <summary>
/// Password hashing. Interface lets us swap implementations (e.g. BCrypt, Argon2) for tests or upgrades.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>Hashes a password for storage.</summary>
    string Hash(string password);

    /// <summary>Checks if a password matches the stored hash.</summary>
    bool Verify(string password, string hash);
}
