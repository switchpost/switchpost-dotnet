// Copyright 2026 SwitchPost Authors
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System.Text.Json;
using FluentAssertions;
using Reqnroll;
using SwitchPost.Models;

namespace SwitchPost.E2E.StepDefinitions;

[Binding]
public class GivenSteps(E2EContext ctx)
{
    [Given(@"a SwitchPost client with valid credentials")]
    public void GivenAClientWithValidCredentials()
    {
        ctx.Client.Should().NotBeNull();
    }

    [Given(@"a SwitchPost client with no credentials")]
    public void GivenAClientWithNoCredentials()
    {
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";
        ctx.Client = new SwitchPostClient(new SwitchPostClientOptions
        {
            BaseUrl = baseUrl,
            ApiKey = "invalid-key-for-testing",
        });
    }

    [Given(@"a SwitchPost client with API key ""([^""]*)""")]
    public void GivenAClientWithApiKey(string apiKey)
    {
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";
        ctx.Client = new SwitchPostClient(new SwitchPostClientOptions
        {
            BaseUrl = baseUrl,
            ApiKey = apiKey,
        });
    }

    [Given(@"a SwitchPost client with admin credentials")]
    public void GivenAClientWithAdminCredentials()
    {
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";
        var adminKey = Environment.GetEnvironmentVariable("E2E_ADMIN_KEY") ?? "e2e-admin-key";
        ctx.Client = new SwitchPostClient(new SwitchPostClientOptions
        {
            BaseUrl = baseUrl,
            ApiKey = adminKey,
        });
    }

    [Given(@"a task exists with the following properties:")]
    public async System.Threading.Tasks.Task GivenATaskExists(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var name = props.GetValueOrDefault("name", "e2e-task-" + Guid.NewGuid().ToString("N")[..8]);

        var executor = ctx.PendingExecutor ?? new TaskExecutor("http",
            JsonDocument.Parse("{\"url\": \"https://httpbin.org/post\"}").RootElement);
        ctx.PendingExecutor = null;

        var createParams = new CreateTaskParams
        {
            Name = name,
            Executor = executor,
            TimeoutMs = props.TryGetValue("timeout_ms", out var t) ? int.Parse(t) : null,
            StoreResponse = props.TryGetValue("store_response", out var sr) ? bool.Parse(sr) : null,
            MaxConcurrency = props.TryGetValue("max_concurrency", out var mc) ? int.Parse(mc) : null,
            ResultTtlSeconds = props.TryGetValue("result_ttl_seconds", out var rts) ? int.Parse(rts) : null,
            RetryPolicy = ctx.PendingRetryPolicy,
            RateLimit = ctx.PendingRateLimit,
        };
        ctx.PendingRetryPolicy = null;
        ctx.PendingRateLimit = null;

        var task = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.CreateAsync(createParams), 201);
        if (task != null)
        {
            if (ctx.Task == null)
            {
                ctx.Task = task;
                ctx.TaskId = task.Id;
                ctx.ParentTaskId = task.Id;
            }
            else
            {
                ctx.SecondTask = task;
                ctx.SecondTaskId = task.Id;
            }
            ctx.CreatedTaskIds.Add(task.Id);
        }
    }

    [Given(@"another task exists with the following properties:")]
    public async System.Threading.Tasks.Task GivenAnotherTaskExists(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var name = props.GetValueOrDefault("name", "e2e-task-" + Guid.NewGuid().ToString("N")[..8]);

        var executor = ctx.PendingExecutor ?? new TaskExecutor("http",
            JsonDocument.Parse("{\"url\": \"https://httpbin.org/post\"}").RootElement);
        ctx.PendingExecutor = null;

        var createParams = new CreateTaskParams
        {
            Name = name,
            Executor = executor,
        };
        var task = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.CreateAsync(createParams), 201);
        if (task != null)
        {
            ctx.SecondTask = task;
            ctx.SecondTaskId = task.Id;
            ctx.CreatedTaskIds.Add(task.Id);
        }
    }

    [Given(@"the task has an executor:")]
    public void GivenTheTaskHasAnExecutor(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        ctx.PendingExecutor = new TaskExecutor(
            props.GetValueOrDefault("type", "http"),
            JsonDocument.Parse(props.GetValueOrDefault("config", "{\"url\":\"https://httpbin.org/post\"}")).RootElement);
    }

    [Given(@"the task has a retry policy:")]
    public void GivenTheTaskHasARetryPolicy(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        ctx.PendingRetryPolicy = new RetryPolicy(
            MaxAttempts: int.Parse(props.GetValueOrDefault("max_attempts", "3")),
            InitialDelayMs: int.Parse(props.GetValueOrDefault("initial_delay_ms", "1000")),
            Multiplier: double.Parse(props.GetValueOrDefault("multiplier", "2.0")),
            MaxDelayMs: int.Parse(props.GetValueOrDefault("max_delay_ms", "30000"))
        );
    }

    [Given(@"the task has a rate limit:")]
    public void GivenTheTaskHasARateLimit(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        ctx.PendingRateLimit = new RateLimit(
            MaxPerSecond: int.Parse(props.GetValueOrDefault("max_per_second", "10"))
        );
    }

    [Given(@"I create a trigger on the task with the following properties:")]
    [When(@"I create a trigger on the task with the following properties:")]
    public async System.Threading.Tasks.Task GivenICreateATriggerOnTheTask(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var taskId = ctx.TaskId!;

        var createParams = new CreateTriggerParams
        {
            Name = props.GetValueOrDefault("name", "default-trigger"),
            Type = props.GetValueOrDefault("type", "http"),
            Schedule = props.GetValueOrDefault("schedule", null!),
            Timezone = props.GetValueOrDefault("timezone", null!),
            Enabled = props.TryGetValue("enabled", out var en) ? bool.Parse(en) : null,
            SourceTaskId = props.TryGetValue("source_task_id", out var stid) ? Helpers.SubstitutePlaceholders(stid, ctx) : null,
            OnStatus = props.GetValueOrDefault("on_status", null!),
            ForwardResult = props.TryGetValue("forward_result", out var fr) ? bool.Parse(fr) : null,
            DelaySeconds = props.TryGetValue("delay_seconds", out var ds) ? int.Parse(ds) : null,
            IdempotencyKeyExpr = props.GetValueOrDefault("idempotency_key_expr", null!),
            DefaultPayload = props.TryGetValue("default_payload", out var dp) ? Helpers.ParseJsonElement(dp) : null,
            HeartbeatIntervalMs = props.TryGetValue("heartbeat_interval_ms", out var hims) ? int.Parse(hims) : null,
            HeartbeatSchedule = props.GetValueOrDefault("heartbeat_schedule", null!),
            HeartbeatTimezone = props.GetValueOrDefault("heartbeat_timezone", null!),
            CheckinMarginMs = props.TryGetValue("checkin_margin_ms", out var cms) ? int.Parse(cms) : null,
            MaxRuntimeMs = props.TryGetValue("max_runtime_ms", out var mrms) ? int.Parse(mrms) : null,
            FailureThreshold = props.TryGetValue("failure_threshold", out var ft) ? int.Parse(ft) : null,
            RecoveryThreshold = props.TryGetValue("recovery_threshold", out var rt) ? int.Parse(rt) : null,
        };

        var trigger = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Triggers.CreateAsync(taskId, createParams), 201);
        if (trigger != null)
        {
            ctx.Trigger = trigger;
            ctx.TriggerId = trigger.Id;
            ctx.CreatedTriggers.Add((taskId, trigger.Id));
            ctx.CheckinTokens = trigger.CheckinTokens;
            if (trigger.CheckinTokens is { Length: > 0 })
                ctx.CurrentToken = trigger.CheckinTokens[0];
        }
    }

    [Given(@"a principal exists with the following properties:")]
    public async System.Threading.Tasks.Task GivenAPrincipalExists(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var createParams = new CreatePrincipalParams
        {
            Type = props.GetValueOrDefault("type", "api_key"),
            Name = props.GetValueOrDefault("name", "e2e-principal-" + Guid.NewGuid().ToString("N")[..8]),
            Email = props.GetValueOrDefault("email", null!),
            ExpiresAt = props.GetValueOrDefault("expires_at", null!),
        };

        var resp = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Principals.CreateAsync(createParams), 201);
        if (resp != null)
        {
            ctx.PrincipalResponse = resp;
            ctx.Principal = resp.Principal;
            ctx.PrincipalId = resp.Principal.Id;
            ctx.ReturnedApiKey = resp.ApiKey;
            ctx.CreatedPrincipalIds.Add(resp.Principal.Id);
        }
    }

    [Given(@"another principal exists with the following properties:")]
    public async System.Threading.Tasks.Task GivenAnotherPrincipalExists(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var createParams = new CreatePrincipalParams
        {
            Type = props.GetValueOrDefault("type", "api_key"),
            Name = props.GetValueOrDefault("name", "e2e-principal-" + Guid.NewGuid().ToString("N")[..8]),
        };

        var resp = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Principals.CreateAsync(createParams), 201);
        if (resp != null)
        {
            ctx.SecondPrincipal = resp.Principal;
            ctx.SecondPrincipalId = resp.Principal.Id;
            ctx.CreatedPrincipalIds.Add(resp.Principal.Id);
        }
    }

    [Given(@"a run has been submitted for the task")]
    public async System.Threading.Tasks.Task GivenARunHasBeenSubmitted()
    {
        var run = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.SubmitRunAsync(ctx.TaskId!), 202);
        if (run != null)
        {
            ctx.Run = run;
            ctx.RunId = run.Id;
        }
    }

    [Given(@"another run has been submitted for the task")]
    public async System.Threading.Tasks.Task GivenAnotherRunHasBeenSubmitted()
    {
        var run = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.SubmitRunAsync(ctx.TaskId!), 202);
        if (run != null)
        {
            ctx.Run = run;
            ctx.RunId = run.Id;
        }
    }
}
