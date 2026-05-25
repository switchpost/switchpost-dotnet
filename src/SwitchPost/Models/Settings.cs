namespace SwitchPost.Models;

public sealed record TenantSettings(
	int Version, int DefaultMaxAttempts, int DefaultInitialDelayMs,
	string[]? WebhookAllowedDomains, bool OauthAutoProvisioning,
	int ApiRateLimitPerMinute, int ApiRateLimitBurstSize,
	int MaxBatchSize, int DefaultPriority, int? DefaultResultTtlSeconds);

public sealed record SystemSettings(
	int MaxTasksPerTenant, int MaxConcurrentRunsPerTenant,
	int DefaultWorkerConcurrency, int RunArchivalBatchSize,
	int? RunArchivalAfterDays);
