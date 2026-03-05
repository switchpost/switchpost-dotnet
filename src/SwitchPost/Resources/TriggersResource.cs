using SwitchPost.Models;
using Task = System.Threading.Tasks.Task;

namespace SwitchPost.Resources;

public sealed class TriggersResource : BaseResource
{
	internal TriggersResource(HttpClient httpClient, SwitchPostClientOptions options) : base(httpClient, options) { }

	public Task<IReadOnlyList<Trigger>> ListAsync(string taskId, CancellationToken ct = default)
		=> SimpleListAsync<Trigger>($"/tasks/{Uri.EscapeDataString(taskId)}/triggers", ct);

	public Task<Trigger> GetAsync(string taskId, string triggerId, CancellationToken ct = default)
		=> RequestAsync<Trigger>(HttpMethod.Get, $"/tasks/{Uri.EscapeDataString(taskId)}/triggers/{Uri.EscapeDataString(triggerId)}", ct: ct);

	public Task<Trigger> CreateAsync(string taskId, CreateTriggerParams parameters, CancellationToken ct = default)
		=> RequestAsync<Trigger>(HttpMethod.Post, $"/tasks/{Uri.EscapeDataString(taskId)}/triggers", body: parameters, ct: ct);

	public Task<Trigger> UpdateAsync(string taskId, string triggerId, UpdateTriggerParams parameters, CancellationToken ct = default)
		=> RequestAsync<Trigger>(HttpMethod.Patch, $"/tasks/{Uri.EscapeDataString(taskId)}/triggers/{Uri.EscapeDataString(triggerId)}", body: parameters, ct: ct);

	public Task DeleteAsync(string taskId, string triggerId, CancellationToken ct = default)
		=> RequestVoidAsync(HttpMethod.Delete, $"/tasks/{Uri.EscapeDataString(taskId)}/triggers/{Uri.EscapeDataString(triggerId)}", ct: ct);
}
