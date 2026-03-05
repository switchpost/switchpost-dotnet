using SwitchPost.Models;

namespace SwitchPost.Resources;

public sealed class AdminResource : BaseResource
{
	internal AdminResource(HttpClient httpClient, SwitchPostClientOptions options) : base(httpClient, options) { }

	public Task<SystemSettings> GetSettingsAsync(CancellationToken ct = default)
		=> RequestAsync<SystemSettings>(HttpMethod.Get, "/admin/settings", ct: ct);

	public Task<SystemSettings> UpdateSettingsAsync(SystemSettings parameters, CancellationToken ct = default)
		=> RequestAsync<SystemSettings>(HttpMethod.Put, "/admin/settings", body: parameters, ct: ct);

	public Task<CreateTenantResponse> CreateTenantAsync(CreateTenantParams parameters, CancellationToken ct = default)
		=> RequestAsync<CreateTenantResponse>(HttpMethod.Post, "/admin/tenants", body: parameters, ct: ct);
}
