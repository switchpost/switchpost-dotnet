namespace SwitchPost.Models;

public sealed record TaskResultMeta(
	string Id, string AttemptId, string RunId, int StatusCode,
	string BlobUrl, string StoredAt, string? ContentType,
	long? ContentLength, string? ExpiresAt, object? ResponseHeaders);
