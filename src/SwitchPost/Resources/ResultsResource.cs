using SwitchPost.Models;

namespace SwitchPost.Resources;

public sealed class ResultsResource : BaseResource
{
	internal ResultsResource(HttpClient httpClient, SwitchPostClientOptions options) : base(httpClient, options) { }

	public Task<TaskResultMeta> GetMetadataAsync(string runId, CancellationToken ct = default)
		=> RequestAsync<TaskResultMeta>(HttpMethod.Get, $"/runs/{Uri.EscapeDataString(runId)}/result", ct: ct);

	public Task<Stream> GetBlobAsync(string runId, CancellationToken ct = default)
		=> RequestStreamAsync(HttpMethod.Get, $"/runs/{Uri.EscapeDataString(runId)}/result/blob", ct);
}
