using System.Text.Json;

namespace SwitchPost.Models;

public sealed record TaskRun(
	string Id, string TaskId, string TriggerId, string Status,
	int MaxAttempts, string EndpointUrl, int Priority,
	JsonElement? Payload, int? MaxConcurrency, int? RateLimitMaxPerSecond,
	string? StartedAt, string? CompletedAt, string? CancelledAt,
	string? CancelledBy, CreatedInfo Created);

public sealed class SubmitRunParams
{
	public JsonElement? Payload { get; init; }
	public string? WebhookUrl { get; init; }
}

public sealed class RunListParams : Pagination.CursorListParams
{
	public string? Status { get; init; }
}

public sealed record BatchRunResponse(IReadOnlyList<TaskRun> Successful, IReadOnlyList<BatchRunError>? Failed);
public sealed record BatchRunError(int Index, string Error);

public sealed class BatchRunParams
{
	public required IReadOnlyList<BatchRunItem> Items { get; init; }
	public string? WebhookUrl { get; init; }
}

public sealed class BatchRunItem
{
	public JsonElement? Payload { get; init; }
	public string? WebhookUrl { get; init; }
}
