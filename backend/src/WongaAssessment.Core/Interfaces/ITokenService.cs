using WongaAssessment.Core.Entities;

namespace WongaAssessment.Core.Interfaces;

/// <summary>
/// JWT token generation.
/// </summary>
public interface ITokenService
{
    /// <summary>Creates a JWT for the user. Token includes id and email.</summary>
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
