namespace SwitchPost.Models;

public sealed record PolicyBinding(
	string Id, string TenantId, string PrincipalId, string Role,
	string ResourceType, string ResourceId, CreatedInfo Created);

public sealed class CreateBindingParams
{
	public required string Role { get; init; }
	public required string ResourceType { get; init; }
	public required string ResourceId { get; init; }
}
