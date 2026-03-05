namespace SwitchPost.Models;

public sealed record Tenant(string Id, string Name, string DisplayName, AuditInfo Audit);

public sealed class CreateTenantParams
{
	public required string Name { get; init; }
	public required string DisplayName { get; init; }
}

public sealed record CreateTenantResponse(Tenant Tenant, string ApiKey, string PrincipalId);
