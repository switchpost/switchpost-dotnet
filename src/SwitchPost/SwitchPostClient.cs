using SwitchPost.Internal;
using SwitchPost.Resources;

namespace SwitchPost;

public sealed class SwitchPostClient : IDisposable
{
	private readonly HttpClient _httpClient;
	private readonly bool _ownsHttpClient;

	public TasksResource Tasks { get; private set; } = null!;
	public TriggersResource Triggers { get; private set; } = null!;
	public RunsResource Runs { get; private set; } = null!;
	public AttemptsResource Attempts { get; private set; } = null!;
	public ResultsResource Results { get; private set; } = null!;
	public WebhooksResource Webhooks { get; private set; } = null!;
	public PrincipalsResource Principals { get; private set; } = null!;
	public BindingsResource Bindings { get; private set; } = null!;
	public SettingsResource Settings { get; private set; } = null!;
	public AdminResource Admin { get; private set; } = null!;

	public SwitchPostClient(SwitchPostClientOptions options)
	{
		var resolved = SwitchPostClientOptions.Resolve(options);
		_httpClient = new HttpClient();
		_ownsHttpClient = true;
		HttpRequestHelpers.ConfigureHeaders(_httpClient, resolved);
		InitResources(resolved);
	}

	public SwitchPostClient(string apiKey) : this(new SwitchPostClientOptions { ApiKey = apiKey }) { }

	public SwitchPostClient(HttpClient httpClient, SwitchPostClientOptions options)
	{
		var resolved = SwitchPostClientOptions.Resolve(options);
		_httpClient = httpClient;
		_ownsHttpClient = false;
		HttpRequestHelpers.ConfigureHeaders(_httpClient, resolved);
		InitResources(resolved);
	}

	private void InitResources(SwitchPostClientOptions resolved)
	{
		Tasks = new TasksResource(_httpClient, resolved);
		Triggers = new TriggersResource(_httpClient, resolved);
		Runs = new RunsResource(_httpClient, resolved);
		Attempts = new AttemptsResource(_httpClient, resolved);
		Results = new ResultsResource(_httpClient, resolved);
		Webhooks = new WebhooksResource(_httpClient, resolved);
		Principals = new PrincipalsResource(_httpClient, resolved);
		Bindings = new BindingsResource(_httpClient, resolved);
		Settings = new SettingsResource(_httpClient, resolved);
		Admin = new AdminResource(_httpClient, resolved);
	}

	public void Dispose()
	{
		if (_ownsHttpClient) _httpClient.Dispose();
	}
}
