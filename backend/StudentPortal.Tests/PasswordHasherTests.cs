using StudentPortal.Api.Services;

namespace StudentPortal.Tests;

public class PasswordHasherTests
{
    private readonly PasswordHasher _sut = new();

    [Fact]
    public void Hash_DoesNotReturnPlainText_AndVerifiesCorrectPassword()
    {
        var hash = _sut.Hash("StrongPass1");

        Assert.DoesNotContain("StrongPass1", hash);
        Assert.True(_sut.Verify("StrongPass1", hash));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        var hash = _sut.Hash("StrongPass1");

        Assert.False(_sut.Verify("WrongPass", hash));
    }

    [Fact]
    public void Hash_SamePasswordTwice_ProducesDifferentHashes_BecauseOfSalt()
    {
        Assert.NotEqual(_sut.Hash("StrongPass1"), _sut.Hash("StrongPass1"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-valid-hash")]
    [InlineData("1.@@@.@@@")]
    public void Verify_MalformedStoredHash_ReturnsFalse(string stored)
    {
        Assert.False(_sut.Verify("anything", stored));
    }
}
