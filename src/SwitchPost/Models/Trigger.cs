using System.Text.Json;

namespace SwitchPost.Models;

public sealed record Trigger(
	string Id, string TaskId, string Type, string Name, bool Enabled,
	string? Schedule, string? Timezone, string? SourceTaskId, string? OnStatus,
	bool? ForwardResult, JsonElement? DefaultPayload, string? PayloadMapping,
	string? QueueAdapterType, JsonElement? QueueAdapterConfig,
	int? DelaySeconds, string? IdempotencyKeyExpr,
	int? HeartbeatIntervalMs, string? HeartbeatSchedule, string? HeartbeatTimezone,
	int? CheckinMarginMs, int? MaxRuntimeMs,
	int? FailureThreshold, int? RecoveryThreshold,
	string[]? CheckinTokens,
	string? LastFiredAt, string? NextFireAt, AuditInfo Audit);

public sealed class CreateTriggerParams
{
	public required string Name { get; init; }
	public required string Type { get; init; }
	public string? Schedule { get; init; }
	public string? Timezone { get; init; }
	public string? SourceTaskId { get; init; }
	public string? OnStatus { get; init; }
	public bool? ForwardResult { get; init; }
	public JsonElement? DefaultPayload { get; init; }
	public bool? Enabled { get; init; }
	public int? DelaySeconds { get; init; }
	public string? IdempotencyKeyExpr { get; init; }
	public int? HeartbeatIntervalMs { get; init; }
	public string? HeartbeatSchedule { get; init; }
	public string? HeartbeatTimezone { get; init; }
	public int? CheckinMarginMs { get; init; }
	public int? MaxRuntimeMs { get; init; }
	public int? FailureThreshold { get; init; }
	public int? RecoveryThreshold { get; init; }
}

public sealed class UpdateTriggerParams
{
	public string? Name { get; init; }
	public string? Schedule { get; init; }
	public string? Timezone { get; init; }
	public string? SourceTaskId { get; init; }
	public string? OnStatus { get; init; }
	public bool? ForwardResult { get; init; }
	public JsonElement? DefaultPayload { get; init; }
	public bool? Enabled { get; init; }
	public int? DelaySeconds { get; init; }
	public string? IdempotencyKeyExpr { get; init; }
}
