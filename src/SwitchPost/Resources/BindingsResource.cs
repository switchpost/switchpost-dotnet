using SwitchPost.Models;
using Task = System.Threading.Tasks.Task;

namespace SwitchPost.Resources;

public sealed class BindingsResource : BaseResource
{
	internal BindingsResource(HttpClient httpClient, SwitchPostClientOptions options) : base(httpClient, options) { }

	public Task<IReadOnlyList<PolicyBinding>> ListAsync(string principalId, CancellationToken ct = default)
		=> SimpleListAsync<PolicyBinding>($"/principals/{Uri.EscapeDataString(principalId)}/bindings", ct);

	public Task<PolicyBinding> CreateAsync(string principalId, CreateBindingParams parameters, CancellationToken ct = default)
		=> RequestAsync<PolicyBinding>(HttpMethod.Post, $"/principals/{Uri.EscapeDataString(principalId)}/bindings", body: parameters, ct: ct);

	public Task DeleteAsync(string bindingId, CancellationToken ct = default)
		=> RequestVoidAsync(HttpMethod.Delete, $"/bindings/{Uri.EscapeDataString(bindingId)}", ct: ct);
}
