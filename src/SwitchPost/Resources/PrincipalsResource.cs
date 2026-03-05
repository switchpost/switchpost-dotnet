using SwitchPost.Models;
using SwitchPost.Pagination;
using Task = System.Threading.Tasks.Task;

namespace SwitchPost.Resources;

public sealed class PrincipalsResource : BaseResource
{
	internal PrincipalsResource(HttpClient httpClient, SwitchPostClientOptions options) : base(httpClient, options) { }

	public Task<OffsetPage<Principal>> ListAsync(ListParams? parameters = null, CancellationToken ct = default)
		=> OffsetListAsync<Principal>("/principals", parameters, ct);

	public IAsyncEnumerable<Principal> ListAutoPagingAsync(ListParams? parameters = null, CancellationToken ct = default)
		=> OffsetAutoPagingAsync<Principal>("/principals", parameters, ct);

	public Task<Principal> GetAsync(string principalId, CancellationToken ct = default)
		=> RequestAsync<Principal>(HttpMethod.Get, $"/principals/{Uri.EscapeDataString(principalId)}", ct: ct);

	public Task<CreatePrincipalResponse> CreateAsync(CreatePrincipalParams parameters, CancellationToken ct = default)
		=> RequestAsync<CreatePrincipalResponse>(HttpMethod.Post, "/principals", body: parameters, ct: ct);

	public Task DeleteAsync(string principalId, CancellationToken ct = default)
		=> RequestVoidAsync(HttpMethod.Delete, $"/principals/{Uri.EscapeDataString(principalId)}", ct: ct);

	public Task<CreatePrincipalResponse> RotateKeyAsync(string principalId, CancellationToken ct = default)
		=> RequestAsync<CreatePrincipalResponse>(HttpMethod.Post, $"/principals/{Uri.EscapeDataString(principalId)}/rotate-key", ct: ct);
}
