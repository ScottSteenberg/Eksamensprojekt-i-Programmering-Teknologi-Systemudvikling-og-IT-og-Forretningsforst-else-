namespace IronmanApp.Services;

public static class WebsiteUrlValidator
{
    public static bool IsValid(string? website)
    {
        if (string.IsNullOrWhiteSpace(website))
        {
            return true;
        }

        return Uri.TryCreate(website.Trim(), UriKind.Absolute, out Uri? uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps) &&
            !string.IsNullOrWhiteSpace(uri.Host);
    }
}
