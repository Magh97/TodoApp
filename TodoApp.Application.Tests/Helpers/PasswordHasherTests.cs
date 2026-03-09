using TodoApp.Application.Helpers;

namespace TodoApp.Application.Tests.Helpers;

public class PasswordHasherTests
{
    [Fact]
    public void HashPassword_ShouldReturnDifferentHash_ForSamePassword()
    {
        var password = "MySecurePassword123!";

        var hash1 = PasswordHasher.HashPassword(password);
        var hash2 = PasswordHasher.HashPassword(password);

        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void VerifyPassword_ShouldReturnTrue_WhenPasswordMatches()
    {
        var password = "MySecurePassword123!";
        var hash = PasswordHasher.HashPassword(password);

        var isValid = PasswordHasher.VerifyPassword(password, hash);

        Assert.True(isValid);
    }

    [Fact]
    public void VerifyPassword_ShouldReturnFalse_WhenPasswordDoesNotMatch()
    {
        var password = "MySecurePassword123!";
        var hash = PasswordHasher.HashPassword(password);

        var isValid = PasswordHasher.VerifyPassword("WrongPassword!", hash);

        Assert.False(isValid);
    }
}
