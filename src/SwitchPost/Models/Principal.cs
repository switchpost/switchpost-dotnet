namespace SwitchPost.Models;

public sealed record Principal(
	string Id, string Type, string Name, string? Email,
	string? OauthProvider, string? OauthSubject, string? KeyPrefix,
	string? ExpiresAt, string? LastSeenAt, AuditInfo Audit);

public sealed class CreatePrincipalParams
{
	public required string Type { get; init; }
	public required string Name { get; init; }
	public string? Email { get; init; }
	public string? OauthProvider { get; init; }
	public string? OauthSubject { get; init; }
	public string? ExpiresAt { get; init; }
}

public sealed record CreatePrincipalResponse(Principal Principal, string? ApiKey);
