using IronmanApp.Services;
using Microsoft.AspNetCore.Http;

namespace UnitTests;

public class ThemePreferenceTests
{
    private static DefaultHttpContext CreateHttpContext(string? queryTheme = null, string? cookieTheme = null)
    {
        var httpContext = new DefaultHttpContext();

        if (queryTheme is not null)
        {
            httpContext.Request.QueryString = new QueryString($"?theme={queryTheme}");
        }

        if (cookieTheme is not null)
        {
            httpContext.Request.Headers.Cookie = $"theme={cookieTheme}";
        }

        return httpContext;
    }

    [Theory]
    [InlineData("dark", ThemePreference.DarkTheme)]
    [InlineData("light", ThemePreference.LightTheme)]
    public void GetCurrentTheme_WithKnownThemeInQuery_ReturnsThemeFromQuery(string queryTheme, string expectedTheme)
    {
        var httpContext = CreateHttpContext(queryTheme: queryTheme);

        var theme = ThemePreference.GetCurrentTheme(httpContext.Request);

        Assert.Equal(expectedTheme, theme);
    }

    [Fact]
    public void GetCurrentTheme_WithUnknownThemeInQuery_IgnoresTheUnknownTheme()
    {
        var httpContext = CreateHttpContext(queryTheme: "purple");

        var theme = ThemePreference.GetCurrentTheme(httpContext.Request);

        Assert.Equal(ThemePreference.LightTheme, theme);
    }

    [Fact]
    public void GetCurrentTheme_WithDarkThemeInCookie_ReturnsDarkTheme()
    {
        var httpContext = CreateHttpContext(cookieTheme: "dark");

        var theme = ThemePreference.GetCurrentTheme(httpContext.Request);

        Assert.Equal(ThemePreference.DarkTheme, theme);
    }

    [Fact]
    public void GetCurrentTheme_WithUnknownThemeInCookie_ReturnsLightTheme()
    {
        var httpContext = CreateHttpContext(cookieTheme: "purple");

        var theme = ThemePreference.GetCurrentTheme(httpContext.Request);

        Assert.Equal(ThemePreference.LightTheme, theme);
    }

    [Fact]
    public void GetCurrentTheme_WithoutQueryOrCookie_ReturnsLightThemeAsDefault()
    {
        var httpContext = CreateHttpContext();

        var theme = ThemePreference.GetCurrentTheme(httpContext.Request);

        Assert.Equal(ThemePreference.LightTheme, theme);
    }

    [Fact]
    public void GetCurrentTheme_WithThemeInBothQueryAndCookie_QueryWins()
    {
        var httpContext = CreateHttpContext(queryTheme: "light", cookieTheme: "dark");

        var theme = ThemePreference.GetCurrentTheme(httpContext.Request);

        Assert.Equal(ThemePreference.LightTheme, theme);
    }

    [Fact]
    public void SaveRequestedThemeInCookie_WithKnownThemeInQuery_AppendsThemeCookie()
    {
        var httpContext = CreateHttpContext(queryTheme: "dark");

        ThemePreference.SaveRequestedThemeInCookie(httpContext);

        var setCookieHeader = httpContext.Response.Headers["Set-Cookie"].ToString();
        Assert.Contains("theme=dark", setCookieHeader);
    }

    [Fact]
    public void SaveRequestedThemeInCookie_WithoutThemeInQuery_DoesNotAppendCookie()
    {
        var httpContext = CreateHttpContext();

        ThemePreference.SaveRequestedThemeInCookie(httpContext);

        Assert.False(httpContext.Response.Headers.ContainsKey("Set-Cookie"));
    }

    [Fact]
    public void SaveRequestedThemeInCookie_WithUnknownThemeInQuery_DoesNotAppendCookie()
    {
        var httpContext = CreateHttpContext(queryTheme: "purple");

        ThemePreference.SaveRequestedThemeInCookie(httpContext);

        Assert.False(httpContext.Response.Headers.ContainsKey("Set-Cookie"));
    }

    [Fact]
    public void BuildThemeToggleUrl_WithLightTheme_BuildsUrlForDarkTheme()
    {
        var httpContext = CreateHttpContext();
        httpContext.Request.Path = "/DisplayCoaches";

        var url = ThemePreference.BuildThemeToggleUrl(httpContext.Request);

        Assert.Equal("/DisplayCoaches?theme=dark", url);
    }

    [Fact]
    public void BuildThemeToggleUrl_WithDarkTheme_BuildsUrlForLightTheme()
    {
        var httpContext = CreateHttpContext(queryTheme: "dark");
        httpContext.Request.Path = "/DisplayCoaches";

        var url = ThemePreference.BuildThemeToggleUrl(httpContext.Request);

        Assert.Equal("/DisplayCoaches?theme=light", url);
    }

    [Fact]
    public void BuildThemeToggleUrl_KeepsOtherQueryParameters_AndReplacesTheme()
    {
        var httpContext = CreateHttpContext(queryTheme: "dark");
        httpContext.Request.Path = "/DisplayCoaches";
        httpContext.Request.QueryString = new QueryString("?theme=dark&coachProfileId=3");

        var url = ThemePreference.BuildThemeToggleUrl(httpContext.Request);

        Assert.Equal("/DisplayCoaches?coachProfileId=3&theme=light", url);
    }
}
