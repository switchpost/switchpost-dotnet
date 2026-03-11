namespace SwitchPost.Tests.Helpers;

public static class Fixtures
{
	public static Dictionary<string, object?> WireTask(Dictionary<string, object?>? overrides = null)
	{
		var task = new Dictionary<string, object?>
		{
			["id"] = "tsk_4K7fR9pLm2nQwXvY8cJH3",
			["name"] = "send-email",
			["executor"] = new Dictionary<string, object>
			{
				["type"] = "http",
				["config"] = new Dictionary<string, object> { ["url"] = "https://example.com/api/send-email" },
			},
			["timeout_ms"] = 30000,
			["retry_policy"] = new Dictionary<string, object>
			{
				["max_attempts"] = 3, ["initial_delay_ms"] = 1000,
				["multiplier"] = 2.0, ["max_delay_ms"] = 60000,
			},
			["store_response"] = true,
			["max_concurrency"] = 10,
			["rate_limit"] = new Dictionary<string, object> { ["max_per_second"] = 100 },
			["result_ttl_seconds"] = 86400,
			["default_delay_seconds"] = 0,
			["idempotency_cooldown_seconds"] = 0,
			["audit"] = new Dictionary<string, object>
			{
				["created_at"] = "2025-01-15T10:00:00Z", ["created_by"] = "prn_abc",
				["updated_at"] = "2025-01-15T10:00:00Z", ["updated_by"] = "prn_abc",
			},
		};
		if (overrides is not null) foreach (var kv in overrides) task[kv.Key] = kv.Value;
		return task;
	}

	public static Dictionary<string, object?> WireTaskRun(Dictionary<string, object?>? overrides = null)
	{
		var run = new Dictionary<string, object?>
		{
			["id"] = "run_9xL5wKnY8cJH2fX3rQ4s",
			["task_id"] = "tsk_4K7fR9pLm2nQwXvY8cJH3",
			["trigger_id"] = "trg_abc",
			["status"] = "PENDING",
			["max_attempts"] = 3,
			["executor"] = new Dictionary<string, object>
			{
				["type"] = "http",
				["config"] = new Dictionary<string, object> { ["url"] = "https://example.com/api/send-email" },
			},
			["priority"] = 0,
			["scheduled_at"] = "2025-01-15T10:00:00Z",
			["created"] = new Dictionary<string, object>
			{
				["created_at"] = "2025-01-15T10:00:00Z", ["created_by"] = "prn_abc",
			},
		};
		if (overrides is not null) foreach (var kv in overrides) run[kv.Key] = kv.Value;
		return run;
	}

	public static Dictionary<string, object?> WireOffsetList(object[] items, int? offset = null, int? limit = null, int? total = null)
		=> new()
		{
			["items"] = items, ["total"] = total ?? items.Length,
			["offset"] = offset ?? 0, ["limit"] = limit ?? 50,
		};

	public static Dictionary<string, object?> WireCursorList(object[] items, bool hasMore = false, string? nextCursor = null)
		=> new()
		{
			["items"] = items, ["has_more"] = hasMore,
			["next_cursor"] = nextCursor, ["prev_cursor"] = (string?)null,
		};

	public static Dictionary<string, object?> WireError(int status, string title, string detail)
		=> new()
		{
			["type"] = "about:blank", ["title"] = title,
			["detail"] = detail, ["status"] = status,
		};

	public static SwitchPostClient CreateClient(MockHttpHandler handler)
	{
		var httpClient = new HttpClient(handler);
		return new SwitchPostClient(httpClient, new SwitchPostClientOptions
		{
			BaseUrl = "https://switchpost.example.com",
			ApiKey = "sp_test_abc123",
		});
	}
}
