namespace SwitchPost.Models;

public sealed record Webhook(string Id, string RunId, string Url, string? SecretRef, CreatedInfo Created);

public sealed class CreateWebhookParams
{
	public required string Url { get; init; }
	public string? Secret { get; init; }
}
