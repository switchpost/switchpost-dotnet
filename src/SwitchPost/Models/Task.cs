using System.Text.Json;

namespace SwitchPost.Models;

public sealed record Task(
	string Id, string Name, string EndpointUrl, int TimeoutMs,
	RetryPolicy RetryPolicy, int[]? SuccessCodes, int[]? PermanentFailureCodes,
	bool StoreResponse, int? MaxConcurrency, RateLimit? RateLimit,
	int? ResultTtlSeconds, AuditInfo Audit);

public sealed class CreateTaskParams
{
	public required string Name { get; init; }
	public required string EndpointUrl { get; init; }
	public int? TimeoutMs { get; init; }
	public RetryPolicy? RetryPolicy { get; init; }
	public int[]? SuccessCodes { get; init; }
	public int[]? PermanentFailureCodes { get; init; }
	public bool? StoreResponse { get; init; }
	public int? MaxConcurrency { get; init; }
	public RateLimit? RateLimit { get; init; }
	public int? ResultTtlSeconds { get; init; }
}

public sealed class UpdateTaskParams
{
	public string? EndpointUrl { get; init; }
	public int? TimeoutMs { get; init; }
	public RetryPolicy? RetryPolicy { get; init; }
	public int[]? SuccessCodes { get; init; }
	public int[]? PermanentFailureCodes { get; init; }
	public bool? StoreResponse { get; init; }
	public int? MaxConcurrency { get; init; }
	public RateLimit? RateLimit { get; init; }
	public int? ResultTtlSeconds { get; init; }
}
