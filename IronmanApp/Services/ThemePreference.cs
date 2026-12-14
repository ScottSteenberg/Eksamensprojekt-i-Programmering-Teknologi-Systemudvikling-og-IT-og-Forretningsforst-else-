using Microsoft.AspNetCore.WebUtilities;

namespace IronmanApp.Services;

// Lyst/mørkt tema uden JavaScript.
// Sol/måne-knappen er et link med ?theme=dark eller ?theme=light.
// Valget gemmes i en cookie (ligesom sproget), og _Layout.cshtml skriver
// data-bs-theme="dark" eller "light" på <html>, når siden bliver lavet på serveren.
public static class ThemePreference
{
    public const string LightTheme = "light";
    public const string DarkTheme = "dark";

    private const string ThemeQueryKey = "theme";
    private const string ThemeCookieName = "theme";

    // Kaldes fra Program.cs ved hver request: gemmer temaet i en cookie, hvis linket blev klikket
    public static void SaveRequestedThemeInCookie(HttpContext httpContext)
    {
        string requestedTheme = httpContext.Request.Query[ThemeQueryKey].ToString();
        if (!IsKnownTheme(requestedTheme))
        {
            return;
        }

        CookieOptions cookieOptions = new CookieOptions
        {
            IsEssential = true,
            Expires = DateTimeOffset.UtcNow.AddYears(1)
        };
        httpContext.Response.Cookies.Append(ThemeCookieName, requestedTheme, cookieOptions);
    }

    // Linket i URL'en vinder over cookien, fordi cookien først kommer med fra næste request
    public static string GetCurrentTheme(HttpRequest request)
    {
        string themeFromQuery = request.Query[ThemeQueryKey].ToString();
        if (IsKnownTheme(themeFromQuery))
        {
            return themeFromQuery;
        }

        string? themeFromCookie = request.Cookies[ThemeCookieName];
        if (themeFromCookie == DarkTheme)
        {
            return DarkTheme;
        }

        return LightTheme;
    }

    // Samme side som nu (inkl. fx ?coachProfileId=3), men med det modsatte tema
    public static string BuildThemeToggleUrl(HttpRequest request)
    {
        string newTheme = DarkTheme;
        if (GetCurrentTheme(request) == DarkTheme)
        {
            newTheme = LightTheme;
        }

        Dictionary<string, string?> queryParameters = new Dictionary<string, string?>();
        foreach (KeyValuePair<string, Microsoft.Extensions.Primitives.StringValues> parameter in request.Query)
        {
            if (parameter.Key != ThemeQueryKey)
            {
                queryParameters[parameter.Key] = parameter.Value.ToString();
            }
        }
        queryParameters[ThemeQueryKey] = newTheme;

        string currentPath = request.PathBase + request.Path;
        return QueryHelpers.AddQueryString(currentPath, queryParameters);
    }

    private static bool IsKnownTheme(string? themeName)
    {
        return themeName == LightTheme || themeName == DarkTheme;
    }
}
