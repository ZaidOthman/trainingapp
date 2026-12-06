using TrainingApp.Services;

namespace TrainingApp.Tests;

public class PasswordServiceTests
{
    private readonly PasswordService _service = new();

    [Fact]
    public void HashPassword_SamePasswordTwice_GivesDifferentSaltsAndHashes()
    {
        var first = _service.HashPassword("Secret@123");
        var second = _service.HashPassword("Secret@123");

        Assert.NotEqual(first.Salt, second.Salt);
        Assert.NotEqual(first.Hash, second.Hash);
    }

    [Fact]
    public void HashPassword_NeverReturnsThePlainPassword()
    {
        var result = _service.HashPassword("Secret@123");

        Assert.DoesNotContain("Secret@123", result.Hash);
    }

    [Fact]
    public void Verify_CorrectPassword_ReturnsTrue()
    {
        var stored = _service.HashPassword("Secret@123");

        Assert.True(_service.Verify("Secret@123", stored.Hash, stored.Salt));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        var stored = _service.HashPassword("Secret@123");

        Assert.False(_service.Verify("secret@123", stored.Hash, stored.Salt));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void HashPassword_EmptyPassword_Throws(string password)
    {
        Assert.Throws<ArgumentException>(() => _service.HashPassword(password));
    }

    [Fact]
    public void Verify_DamagedStoredValues_ReturnsFalseInsteadOfCrashing()
    {
        Assert.False(_service.Verify("Secret@123", "not-base64!!", "also-not-base64!!"));
    }

    [Fact]
    public void Verify_EmptyInput_ReturnsFalse()
    {
        var stored = _service.HashPassword("Secret@123");

        Assert.False(_service.Verify("", stored.Hash, stored.Salt));
    }
}
