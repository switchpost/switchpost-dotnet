using System.Text.Json;

namespace SwitchPost.Models;

public sealed record TaskExecutor(string Type, JsonElement Config);

public sealed record Task(
	string Id, string Name, TaskExecutor Executor, int TimeoutMs,
	RetryPolicy RetryPolicy, bool StoreResponse, int? MaxConcurrency,
	RateLimit? RateLimit, int? ResultTtlSeconds, int DefaultDelaySeconds,
	string? ConcurrencyOverflowPolicy, string? IdempotencyPolicy,
	int IdempotencyCooldownSeconds, AuditInfo Audit);

public sealed class CreateTaskParams
{
	public required string Name { get; init; }
	public required TaskExecutor Executor { get; init; }
	public int? TimeoutMs { get; init; }
	public RetryPolicy? RetryPolicy { get; init; }
	public bool? StoreResponse { get; init; }
	public int? MaxConcurrency { get; init; }
	public RateLimit? RateLimit { get; init; }
	public int? ResultTtlSeconds { get; init; }
	public int? DefaultDelaySeconds { get; init; }
	public string? ConcurrencyOverflowPolicy { get; init; }
	public string? IdempotencyPolicy { get; init; }
	public int? IdempotencyCooldownSeconds { get; init; }
}

public sealed class UpdateTaskParams
{
	public TaskExecutor? Executor { get; init; }
	public int? TimeoutMs { get; init; }
	public RetryPolicy? RetryPolicy { get; init; }
	public bool? StoreResponse { get; init; }
	public int? MaxConcurrency { get; init; }
	public RateLimit? RateLimit { get; init; }
	public int? ResultTtlSeconds { get; init; }
	public int? DefaultDelaySeconds { get; init; }
	public string? ConcurrencyOverflowPolicy { get; init; }
	public string? IdempotencyPolicy { get; init; }
	public int? IdempotencyCooldownSeconds { get; init; }
}
