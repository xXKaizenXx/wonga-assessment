using WongaAssessment.Infrastructure.Services;
using Xunit;

namespace WongaAssessment.UnitTests;

/// <summary>
/// BCrypt hasher tests.
/// </summary>
public class BCryptPasswordHasherTests
{
    private readonly BCryptPasswordHasher _hasher = new();

    [Fact]
    public void Hash_ReturnsNonEmptyString()
    {
        var hash = _hasher.Hash("password123");
        Assert.False(string.IsNullOrEmpty(hash));
        Assert.NotEqual("password123", hash);
    }

    [Fact]
    public void Hash_ProducesDifferentHashesForSamePassword()
    {
        // Different salt each time
        var hash1 = _hasher.Hash("password123");
        var hash2 = _hasher.Hash("password123");
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void Verify_ReturnsTrue_WhenPasswordMatches()
    {
        var password = "SecureP@ssw0rd!";
        var hash = _hasher.Hash(password);
        Assert.True(_hasher.Verify(password, hash));
    }

    [Fact]
    public void Verify_ReturnsFalse_WhenPasswordDoesNotMatch()
    {
        var hash = _hasher.Hash("correctpassword");
        Assert.False(_hasher.Verify("wrongpassword", hash));
    }

    [Fact]
    public void Verify_ReturnsFalse_ForEmptyPassword()
    {
        var hash = _hasher.Hash("password");
        Assert.False(_hasher.Verify("", hash));
    }
}
