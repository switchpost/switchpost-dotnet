namespace SwitchPost.Models;

public sealed record AuditInfo(string CreatedAt, string CreatedBy, string UpdatedAt, string UpdatedBy);
public sealed record CreatedInfo(string CreatedAt, string CreatedBy);
public sealed record RateLimit(int MaxPerSecond);
public sealed record RetryPolicy(int MaxAttempts, int InitialDelayMs, double Multiplier, int MaxDelayMs);
