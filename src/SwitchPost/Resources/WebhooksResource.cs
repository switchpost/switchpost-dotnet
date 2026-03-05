using SwitchPost.Models;
using Task = System.Threading.Tasks.Task;

namespace SwitchPost.Resources;

public sealed class WebhooksResource : BaseResource
{
	internal WebhooksResource(HttpClient httpClient, SwitchPostClientOptions options) : base(httpClient, options) { }

	public Task<IReadOnlyList<Webhook>> ListAsync(string runId, CancellationToken ct = default)
		=> SimpleListAsync<Webhook>($"/runs/{Uri.EscapeDataString(runId)}/webhooks", ct);

	public Task<Webhook> CreateAsync(string runId, CreateWebhookParams parameters, CancellationToken ct = default)
		=> RequestAsync<Webhook>(HttpMethod.Post, $"/runs/{Uri.EscapeDataString(runId)}/webhooks", body: parameters, ct: ct);

	public Task DeleteAsync(string runId, string webhookId, CancellationToken ct = default)
		=> RequestVoidAsync(HttpMethod.Delete, $"/runs/{Uri.EscapeDataString(runId)}/webhooks/{Uri.EscapeDataString(webhookId)}", ct: ct);
}
