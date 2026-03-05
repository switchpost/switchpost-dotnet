namespace SwitchPost;

public sealed record SwitchPostClientOptions
{
	public string? BaseUrl { get; init; }
	public string? ApiKey { get; init; }
	public string? AccessToken { get; init; }
	public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);
	public string Version { get; init; } = SwitchPostVersion.ApiVersion;

	internal static SwitchPostClientOptions Resolve(SwitchPostClientOptions options)
	{
		var apiKey = options.ApiKey ?? Environment.GetEnvironmentVariable("SWITCHPOST_API_KEY");
		var accessToken = options.AccessToken ?? Environment.GetEnvironmentVariable("SWITCHPOST_ACCESS_TOKEN");

		if (string.IsNullOrWhiteSpace(apiKey) && string.IsNullOrWhiteSpace(accessToken))
			throw new ArgumentException(
				"No authentication provided. Set ApiKey or AccessToken, " +
				"or set the SWITCHPOST_API_KEY or SWITCHPOST_ACCESS_TOKEN environment variable.");

		var baseUrl = options.BaseUrl ?? Environment.GetEnvironmentVariable("SWITCHPOST_API_URL");
		if (string.IsNullOrWhiteSpace(baseUrl))
			throw new ArgumentException(
				"No base URL provided. Set BaseUrl " +
				"or set the SWITCHPOST_API_URL environment variable.");

		return options with
		{
			ApiKey = string.IsNullOrWhiteSpace(apiKey) ? null : apiKey,
			AccessToken = string.IsNullOrWhiteSpace(accessToken) ? null : accessToken,
			BaseUrl = baseUrl.TrimEnd('/'),
		};
	}
}
