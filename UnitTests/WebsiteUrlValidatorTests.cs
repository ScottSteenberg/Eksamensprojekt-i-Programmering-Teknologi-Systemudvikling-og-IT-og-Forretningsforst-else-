using IronmanApp.Services;

namespace UnitTests;

public class WebsiteUrlValidatorTests
{
    [Theory]
    [InlineData("https://www.ironman.com")]
    [InlineData("http://example.com")]
    [InlineData("")]
    [InlineData(null)]
    public void IsValid_AllowsOptionalHttpWebsite(string? website)
    {
        Assert.True(WebsiteUrlValidator.IsValid(website));
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("www.example.com")]
    [InlineData("https:///missing-host")]
    public void IsValid_RejectsInvalidOrUnsafeWebsite(string website)
    {
        Assert.False(WebsiteUrlValidator.IsValid(website));
    }
}
