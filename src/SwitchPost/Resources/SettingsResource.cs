using SwitchPost.Models;

namespace SwitchPost.Resources;

public sealed class SettingsResource : BaseResource
{
	internal SettingsResource(HttpClient httpClient, SwitchPostClientOptions options) : base(httpClient, options) { }

	public Task<TenantSettings> GetAsync(CancellationToken ct = default)
		=> RequestAsync<TenantSettings>(HttpMethod.Get, "/settings", ct: ct);

	public Task<TenantSettings> UpdateAsync(TenantSettings parameters, CancellationToken ct = default)
		=> RequestAsync<TenantSettings>(HttpMethod.Put, "/settings", body: parameters, ct: ct);
}
