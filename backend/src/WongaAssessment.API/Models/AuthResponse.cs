namespace WongaAssessment.API.Models;

/// <summary>
/// Login/register response. Token goes in Authorization header for protected calls.
/// </summary>
public class AuthResponse
{
    /// <summary>JWT. Contains user id and email.</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>Token expiry time.</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>User info so we don't need to call /users/me right away.</summary>
    public UserDto User { get; set; } = null!;
}
