using SwitchPost.Models;
using SwitchPost.Pagination;

namespace SwitchPost.Resources;

public sealed class AttemptsResource : BaseResource
{
	internal AttemptsResource(HttpClient httpClient, SwitchPostClientOptions options) : base(httpClient, options) { }

	public Task<CursorPage<TaskRunAttempt>> ListAsync(string runId, CursorListParams? parameters = null, CancellationToken ct = default)
		=> CursorListAsync<TaskRunAttempt>($"/runs/{Uri.EscapeDataString(runId)}/attempts", parameters, ct: ct);

	public IAsyncEnumerable<TaskRunAttempt> ListAutoPagingAsync(string runId, CursorListParams? parameters = null, CancellationToken ct = default)
		=> CursorAutoPagingAsync<TaskRunAttempt>($"/runs/{Uri.EscapeDataString(runId)}/attempts", parameters, ct: ct);

	public Task<TaskRunAttempt> GetAsync(string runId, string attemptId, CancellationToken ct = default)
		=> RequestAsync<TaskRunAttempt>(HttpMethod.Get, $"/runs/{Uri.EscapeDataString(runId)}/attempts/{Uri.EscapeDataString(attemptId)}", ct: ct);
}
