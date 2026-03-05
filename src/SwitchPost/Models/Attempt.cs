using System.Text.Json;

namespace SwitchPost.Models;

public sealed record TaskRunAttempt(
	string Id, string RunId, int AttemptNumber, string Status,
	string ScheduledAt, string CreatedAt, string CreatedBy,
	string? StartedAt, string? CompletedAt, int? ResponseStatusCode,
	string? ErrorMessage, JsonElement? RequestHeaders, JsonElement? ResponseHeaders);
