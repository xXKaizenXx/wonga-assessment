namespace WongaAssessment.Core.Entities;

/// <summary>
/// User entity. Maps to the Users table.
/// </summary>
public class User
{
    /// <summary>Primary key.</summary>
    public Guid Id { get; set; }

    /// <summary>First name.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Last name.</summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>Email. Unique, used for login.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Password hash (BCrypt). Never store plain text.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Created timestamp.</summary>
    public DateTime CreatedAt { get; set; }
}
