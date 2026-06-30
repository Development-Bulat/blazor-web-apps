namespace Api_Blazor.ApiRequest;

public class ApiSettings
{
    public string ApiBaseUrl { get; set; } = "http://localhost:5293/";

    public string BaseUrl => ApiBaseUrl.TrimEnd('/');

    public string ToAbsolute(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return string.Empty;

        if (relativePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || relativePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return relativePath;

        return $"{BaseUrl}{relativePath}";
    }

    public string ChatHubUrl => $"{BaseUrl}/chat";
}
