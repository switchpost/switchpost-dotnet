using SwitchPost.Models;
using SwitchPost.Pagination;
using Task = System.Threading.Tasks.Task;

namespace SwitchPost.Resources;

public sealed class TasksResource : BaseResource
{
	internal TasksResource(HttpClient httpClient, SwitchPostClientOptions options) : base(httpClient, options) { }

	public Task<OffsetPage<Models.Task>> ListAsync(ListParams? parameters = null, CancellationToken ct = default)
		=> OffsetListAsync<Models.Task>("/tasks", parameters, ct);

	public IAsyncEnumerable<Models.Task> ListAutoPagingAsync(ListParams? parameters = null, CancellationToken ct = default)
		=> OffsetAutoPagingAsync<Models.Task>("/tasks", parameters, ct);

	public Task<Models.Task> GetAsync(string taskId, CancellationToken ct = default)
		=> RequestAsync<Models.Task>(HttpMethod.Get, $"/tasks/{Uri.EscapeDataString(taskId)}", ct: ct);

	public Task<Models.Task> CreateAsync(CreateTaskParams parameters, CancellationToken ct = default)
		=> RequestAsync<Models.Task>(HttpMethod.Post, "/tasks", body: parameters, ct: ct);

	public Task<Models.Task> UpdateAsync(string taskId, UpdateTaskParams parameters, CancellationToken ct = default)
		=> RequestAsync<Models.Task>(HttpMethod.Patch, $"/tasks/{Uri.EscapeDataString(taskId)}", body: parameters, ct: ct);

	public Task DeleteAsync(string taskId, CancellationToken ct = default)
		=> RequestVoidAsync(HttpMethod.Delete, $"/tasks/{Uri.EscapeDataString(taskId)}", ct: ct);

	public Task<TaskRun> SubmitRunAsync(string taskId, SubmitRunParams? parameters = null, CancellationToken ct = default)
		=> RequestAsync<TaskRun>(HttpMethod.Post, $"/tasks/{Uri.EscapeDataString(taskId)}/runs", body: parameters, ct: ct);

	public Task<BatchRunResponse> SubmitBatchAsync(string taskId, BatchRunParams parameters, CancellationToken ct = default)
		=> RequestAsync<BatchRunResponse>(HttpMethod.Post, $"/tasks/{Uri.EscapeDataString(taskId)}/runs/batch", body: parameters, ct: ct);
}
