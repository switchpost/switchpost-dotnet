using SwitchPost.Models;
using SwitchPost.Pagination;
using Task = System.Threading.Tasks.Task;

namespace SwitchPost.Resources;

public sealed class RunsResource : BaseResource
{
	internal RunsResource(HttpClient httpClient, SwitchPostClientOptions options) : base(httpClient, options) { }

	public Task<CursorPage<TaskRun>> ListAsync(string taskId, RunListParams? parameters = null, CancellationToken ct = default)
	{
		var extra = parameters?.Status is not null ? new Dictionary<string, string> { ["status"] = parameters.Status } : null;
		return CursorListAsync<TaskRun>($"/tasks/{Uri.EscapeDataString(taskId)}/runs", parameters, extra, ct);
	}

	public IAsyncEnumerable<TaskRun> ListAutoPagingAsync(string taskId, RunListParams? parameters = null, CancellationToken ct = default)
	{
		var extra = parameters?.Status is not null ? new Dictionary<string, string> { ["status"] = parameters.Status } : null;
		return CursorAutoPagingAsync<TaskRun>($"/tasks/{Uri.EscapeDataString(taskId)}/runs", parameters, extra, ct);
	}

	public Task<TaskRun> GetAsync(string runId, CancellationToken ct = default)
		=> RequestAsync<TaskRun>(HttpMethod.Get, $"/runs/{Uri.EscapeDataString(runId)}", ct: ct);

	public Task<TaskRun> CancelAsync(string runId, CancellationToken ct = default)
		=> RequestAsync<TaskRun>(HttpMethod.Post, $"/runs/{Uri.EscapeDataString(runId)}/cancel", ct: ct);

	public Task<TaskRun> RetryAsync(string runId, CancellationToken ct = default)
		=> RequestAsync<TaskRun>(HttpMethod.Post, $"/runs/{Uri.EscapeDataString(runId)}/retry", ct: ct);
}
