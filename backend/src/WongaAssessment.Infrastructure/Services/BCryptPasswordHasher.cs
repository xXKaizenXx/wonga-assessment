using WongaAssessment.Core.Interfaces;

namespace WongaAssessment.Infrastructure.Services;

/// <summary>
/// BCrypt password hashing. Slows down brute-force attacks and handles salting automatically.
/// </summary>
public class BCryptPasswordHasher : IPasswordHasher
{
    /// <inheritdoc />
    public string Hash(string password)
    {
        // 12 rounds - good balance of security and speed
        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
    }

    /// <inheritdoc />
    public bool Verify(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
