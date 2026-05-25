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
using SwitchPost.Pagination;

namespace SwitchPost.E2E.StepDefinitions;

[Binding]
public class TaskSteps(E2EContext ctx)
{
    // --- Create ---

    [When(@"I create a task with the following properties:")]
    public async System.Threading.Tasks.Task WhenICreateATask(DataTable table)
    {
        var props = Helpers.ParseTable(table);

        // Save first task ID before creating a potentially duplicate one
        if (ctx.Task != null)
        {
            ctx.FirstCreatedTask = ctx.Task;
            ctx.FirstCreatedTaskId = ctx.TaskId;
        }

        var executor = ctx.PendingExecutor ?? new TaskExecutor("http",
            JsonDocument.Parse("{\"url\": \"https://httpbin.org/post\"}").RootElement);
        ctx.PendingExecutor = null;

        var createParams = new CreateTaskParams
        {
            Name = props.GetValueOrDefault("name", "e2e-task-" + Guid.NewGuid().ToString("N")[..8]),
            Executor = executor,
            TimeoutMs = props.TryGetValue("timeout_ms", out var t) ? int.Parse(t) : null,
            StoreResponse = props.TryGetValue("store_response", out var sr) ? bool.Parse(sr) : null,
            MaxConcurrency = props.TryGetValue("max_concurrency", out var mc) ? int.Parse(mc) : null,
            ResultTtlSeconds = props.TryGetValue("result_ttl_seconds", out var rts) ? int.Parse(rts) : null,
            DefaultDelaySeconds = props.TryGetValue("default_delay_seconds", out var dds) ? int.Parse(dds) : null,
            ConcurrencyOverflowPolicy = props.GetValueOrDefault("concurrency_overflow_policy", null!),
            IdempotencyPolicy = props.GetValueOrDefault("idempotency_policy", null!),
            IdempotencyCooldownSeconds = props.TryGetValue("idempotency_cooldown_seconds", out var ics) ? int.Parse(ics) : null,
            RetryPolicy = ctx.PendingRetryPolicy,
            RateLimit = ctx.PendingRateLimit,
        };
        ctx.PendingRetryPolicy = null;
        ctx.PendingRateLimit = null;

        var task = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.CreateAsync(createParams), 201);
        if (task != null)
        {
            ctx.Task = task;
            ctx.TaskId = task.Id;
            ctx.CreatedTaskIds.Add(task.Id);
        }
    }

    [When(@"the task update has an executor:")]
    public void WhenTheTaskUpdateHasAnExecutor(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        ctx.PendingUpdateExecutor = new TaskExecutor(
            props.GetValueOrDefault("type", "http"),
            JsonDocument.Parse(props.GetValueOrDefault("config", "{\"url\":\"https://httpbin.org/post\"}")).RootElement);
    }

    // --- Read ---

    [When(@"I get the task by its ID")]
    public async System.Threading.Tasks.Task WhenIGetTheTaskById()
    {
        var task = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.GetAsync(ctx.TaskId!));
        if (task != null) ctx.Task = task;
    }

    [When(@"I get a task with ID ""([^""]*)""")]
    public async System.Threading.Tasks.Task WhenIGetATaskWithId(string taskId)
    {
        var task = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.GetAsync(taskId));
        if (task != null) ctx.Task = task;
    }

    // --- Update ---

    [When(@"I update the task with the following properties:")]
    public async System.Threading.Tasks.Task WhenIUpdateTheTask(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        RetryPolicy? retryPolicy = null;
        if (props.TryGetValue("retry_policy", out var rp))
        {
            var root = JsonDocument.Parse(rp).RootElement;
            retryPolicy = new RetryPolicy(
                MaxAttempts: root.GetProperty("max_attempts").GetInt32(),
                InitialDelayMs: root.GetProperty("initial_delay_ms").GetInt32(),
                Multiplier: root.GetProperty("multiplier").GetDouble(),
                MaxDelayMs: root.GetProperty("max_delay_ms").GetInt32());
        }

        var updateParams = new UpdateTaskParams
        {
            TimeoutMs = props.TryGetValue("timeout_ms", out var t) ? int.Parse(t) : null,
            StoreResponse = props.TryGetValue("store_response", out var sr) ? bool.Parse(sr) : null,
            MaxConcurrency = props.TryGetValue("max_concurrency", out var mc) ? int.Parse(mc) : null,
            ResultTtlSeconds = props.TryGetValue("result_ttl_seconds", out var rts) ? int.Parse(rts) : null,
            DefaultDelaySeconds = props.TryGetValue("default_delay_seconds", out var dds) ? int.Parse(dds) : null,
            ConcurrencyOverflowPolicy = props.GetValueOrDefault("concurrency_overflow_policy", null!),
            IdempotencyPolicy = props.GetValueOrDefault("idempotency_policy", null!),
            IdempotencyCooldownSeconds = props.TryGetValue("idempotency_cooldown_seconds", out var ics) ? int.Parse(ics) : null,
            RetryPolicy = retryPolicy,
            Executor = ctx.PendingUpdateExecutor,
        };
        ctx.PendingUpdateExecutor = null;

        var task = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.UpdateAsync(ctx.TaskId!, updateParams));
        if (task != null) ctx.Task = task;
    }

    // --- Delete ---

    [When(@"I delete the task")]
    public async System.Threading.Tasks.Task WhenIDeleteTheTask()
    {
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.DeleteAsync(ctx.TaskId!), 204);
        ctx.CreatedTaskIds.Remove(ctx.TaskId!);
    }

    [When(@"I delete a task with ID ""([^""]*)""")]
    public async System.Threading.Tasks.Task WhenIDeleteATaskWithId(string taskId)
    {
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.DeleteAsync(taskId), 204);
        ctx.CreatedTaskIds.Remove(taskId);
    }

    [When(@"I delete the first created task")]
    public async System.Threading.Tasks.Task WhenIDeleteTheFirstCreatedTask()
    {
        ctx.FirstCreatedTaskId.Should().NotBeNull();
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.DeleteAsync(ctx.FirstCreatedTaskId!), 204);
        ctx.CreatedTaskIds.Remove(ctx.FirstCreatedTaskId!);
    }

    [When(@"I delete the parent task")]
    public async System.Threading.Tasks.Task WhenIDeleteTheParentTask()
    {
        ctx.ParentTaskId.Should().NotBeNull();
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.DeleteAsync(ctx.ParentTaskId!), 204);
        ctx.CreatedTaskIds.Remove(ctx.ParentTaskId!);
    }

    [When(@"I delete all tasks with name prefix ""([^""]*)""")]
    public async System.Threading.Tasks.Task WhenIDeleteAllTasksWithPrefix(string prefix)
    {
        var page = await ctx.Client.Tasks.ListAsync(new ListParams { Limit = 200 });
        foreach (var task in page.Items)
        {
            if (task.Name.StartsWith(prefix))
            {
                try
                {
                    await ctx.Client.Tasks.DeleteAsync(task.Id);
                    ctx.CreatedTaskIds.Remove(task.Id);
                }
                catch { }
            }
        }
        ctx.LastStatusCode = 200;
    }

    // --- List ---

    [When(@"I list tasks with limit (\d+) and offset (\d+)")]
    public async System.Threading.Tasks.Task WhenIListTasksWithLimitAndOffset(int limit, int offset)
    {
        var page = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.ListAsync(new ListParams { Limit = limit, Offset = offset }));
        if (page != null) ctx.TaskList = page;
    }

    [When(@"I list tasks")]
    public async System.Threading.Tasks.Task WhenIListTasks()
    {
        var page = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.ListAsync());
        if (page != null) ctx.TaskList = page;
    }

    [When(@"I list tasks using the new client")]
    public async System.Threading.Tasks.Task WhenIListTasksUsingNewClient()
    {
        ctx.AlternateClient.Should().NotBeNull();
        var page = await Helpers.SafeCallAsync(ctx, () => ctx.AlternateClient!.Tasks.ListAsync());
        if (page != null) ctx.TaskList = page;
    }

    // --- Submit run (from tasks feature) ---

    [When(@"I submit a run for the task with payload:")]
    public async System.Threading.Tasks.Task WhenISubmitARunWithPayload(DataTable table)
    {
        var rows = table.Rows;
        var payload = new Dictionary<string, object>();
        foreach (var row in rows)
        {
            payload[row[0]] = Helpers.ParseValue(row[1]);
        }
        var jsonPayload = JsonDocument.Parse(JsonSerializer.Serialize(payload)).RootElement;

        var run = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.SubmitRunAsync(ctx.TaskId!, new SubmitRunParams { Payload = jsonPayload }), 202);
        if (run != null)
        {
            ctx.Run = run;
            ctx.RunId = run.Id;
        }
    }

    [When(@"I submit a run for the task with:")]
    public async System.Threading.Tasks.Task WhenISubmitARunWith(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var submitParams = new SubmitRunParams
        {
            Payload = props.TryGetValue("payload", out var p) ? Helpers.ParseJsonElement(p) : null,
            WebhookUrl = props.GetValueOrDefault("webhook_url", null!),
            DelaySeconds = props.TryGetValue("delay_seconds", out var ds) ? int.Parse(ds) : null,
        };

        var run = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.SubmitRunAsync(ctx.TaskId!, submitParams), 202);
        if (run != null)
        {
            ctx.Run = run;
            ctx.RunId = run.Id;
        }
    }

    [When(@"I submit a run for the task$")]
    public async System.Threading.Tasks.Task WhenISubmitARunForTheTask()
    {
        var run = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.SubmitRunAsync(ctx.TaskId!), 202);
        if (run != null)
        {
            ctx.Run = run;
            ctx.RunId = run.Id;
        }
    }

    // --- Task assertions ---

    [Then(@"the task should have a ""([^""]*)"" prefixed ID")]
    public void ThenTheTaskShouldHavePrefixedId(string prefix)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.Id.Should().StartWith(prefix);
    }

    [Then(@"the task name should be ""([^""]*)""")]
    public void ThenTheTaskNameShouldBe(string expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.Name.Should().Be(expected);
    }

    [Then(@"the task executor type should be ""([^""]*)""")]
    public void ThenTheTaskExecutorTypeShouldBe(string expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.Executor.Type.Should().Be(expected);
    }

    [Then(@"the task executor config url should be ""([^""]*)""")]
    public void ThenTheTaskExecutorConfigUrlShouldBe(string expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.Executor.Config.GetProperty("url").GetString().Should().Be(expected);
    }

    [Then(@"the task executor config success_codes should contain (\d+)")]
    public void ThenTheTaskExecutorConfigSuccessCodesShouldContain(int code)
    {
        ctx.Task.Should().NotBeNull();
        var arr = ctx.Task!.Executor.Config.GetProperty("success_codes");
        arr.EnumerateArray().Select(e => e.GetInt32()).Should().Contain(code);
    }

    [Then(@"the task executor config permanent_failure_codes should contain (\d+)")]
    public void ThenTheTaskExecutorConfigPermanentFailureCodesShouldContain(int code)
    {
        ctx.Task.Should().NotBeNull();
        var arr = ctx.Task!.Executor.Config.GetProperty("permanent_failure_codes");
        arr.EnumerateArray().Select(e => e.GetInt32()).Should().Contain(code);
    }

    [Then(@"the task timeout_ms should be (\d+)")]
    public void ThenTheTaskTimeoutMsShouldBe(int expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.TimeoutMs.Should().Be(expected);
    }

    [Then(@"the task max_concurrency should be (\d+)")]
    public void ThenTheTaskMaxConcurrencyShouldBe(int expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.MaxConcurrency.Should().Be(expected);
    }

    [Then(@"the task store_response should be (true|false)")]
    public void ThenTheTaskStoreResponseShouldBe(bool expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.StoreResponse.Should().Be(expected);
    }

    [Then(@"the task result_ttl_seconds should be (\d+)")]
    public void ThenTheTaskResultTtlSecondsShouldBe(int expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.ResultTtlSeconds.Should().Be(expected);
    }

    [Then(@"the task default_delay_seconds should be (\d+)")]
    public void ThenTheTaskDefaultDelaySecondsShouldBe(int expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.DefaultDelaySeconds.Should().Be(expected);
    }

    [Then(@"the task concurrency_overflow_policy should be ""([^""]*)""")]
    public void ThenTheTaskConcurrencyOverflowPolicyShouldBe(string expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.ConcurrencyOverflowPolicy.Should().Be(expected);
    }

    [Then(@"the task idempotency_policy should be ""([^""]*)""")]
    public void ThenTheTaskIdempotencyPolicyShouldBe(string expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.IdempotencyPolicy.Should().Be(expected);
    }

    [Then(@"the task idempotency_cooldown_seconds should be (\d+)")]
    public void ThenTheTaskIdempotencyCooldownSecondsShouldBe(int expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.IdempotencyCooldownSeconds.Should().Be(expected);
    }

    [Then(@"the task should have audit timestamps")]
    public void ThenTheTaskShouldHaveAuditTimestamps()
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.Audit.Should().NotBeNull();
        ctx.Task.Audit.CreatedAt.Should().NotBeNullOrEmpty();
        ctx.Task.Audit.CreatedBy.Should().NotBeNullOrEmpty();
        ctx.Task.Audit.UpdatedAt.Should().NotBeNullOrEmpty();
        ctx.Task.Audit.UpdatedBy.Should().NotBeNullOrEmpty();
    }

    [Then(@"the task retry_policy max_attempts should be (\d+)")]
    public void ThenTheTaskRetryPolicyMaxAttemptsShouldBe(int expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.RetryPolicy.Should().NotBeNull();
        ctx.Task.RetryPolicy.MaxAttempts.Should().Be(expected);
    }

    [Then(@"the task retry_policy initial_delay_ms should be (\d+)")]
    public void ThenTheTaskRetryPolicyInitialDelayMsShouldBe(int expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.RetryPolicy.Should().NotBeNull();
        ctx.Task.RetryPolicy.InitialDelayMs.Should().Be(expected);
    }

    [Then(@"the task retry_policy multiplier should be (.+)")]
    public void ThenTheTaskRetryPolicyMultiplierShouldBe(double expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.RetryPolicy.Should().NotBeNull();
        ctx.Task.RetryPolicy.Multiplier.Should().Be(expected);
    }

    [Then(@"the task retry_policy max_delay_ms should be (\d+)")]
    public void ThenTheTaskRetryPolicyMaxDelayMsShouldBe(int expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.RetryPolicy.Should().NotBeNull();
        ctx.Task.RetryPolicy.MaxDelayMs.Should().Be(expected);
    }

    [Then(@"the task rate_limit max_per_second should be (\d+)")]
    public void ThenTheTaskRateLimitMaxPerSecondShouldBe(int expected)
    {
        ctx.Task.Should().NotBeNull();
        ctx.Task!.RateLimit.Should().NotBeNull();
        ctx.Task.RateLimit!.MaxPerSecond.Should().Be(expected);
    }

    // --- Task list assertions ---

    [Then(@"the task list should have an ""items"" array")]
    public void ThenTheTaskListShouldHaveItemsArray()
    {
        ctx.TaskList.Should().NotBeNull();
        ctx.TaskList!.Items.Should().NotBeNull();
    }

    [Then(@"the task list should have a ""total"" count of at least (\d+)")]
    public void ThenTheTaskListShouldHaveTotalCountOfAtLeast(int min)
    {
        ctx.TaskList.Should().NotBeNull();
        ctx.TaskList!.Total.Should().BeGreaterThanOrEqualTo(min);
    }

    [Then(@"the task list should have a ""total"" count")]
    public void ThenTheTaskListShouldHaveTotalCount()
    {
        ctx.TaskList.Should().NotBeNull();
        ctx.TaskList!.Total.Should().BeGreaterThanOrEqualTo(0);
    }

    [Then(@"the task list should have an ""offset"" value")]
    public void ThenTheTaskListShouldHaveOffsetValue()
    {
        ctx.TaskList.Should().NotBeNull();
        ctx.TaskList!.Offset.Should().BeGreaterThanOrEqualTo(0);
    }

    [Then(@"the task list should have a ""limit"" value")]
    public void ThenTheTaskListShouldHaveLimitValue()
    {
        ctx.TaskList.Should().NotBeNull();
        ctx.TaskList!.Limit.Should().BeGreaterThan(0);
    }

    [Then(@"the task list ""limit"" should be (\d+)")]
    public void ThenTheTaskListLimitShouldBe(int expected)
    {
        ctx.TaskList.Should().NotBeNull();
        ctx.TaskList!.Limit.Should().Be(expected);
    }

    [Then(@"the task list ""offset"" should be (\d+)")]
    public void ThenTheTaskListOffsetShouldBe(int expected)
    {
        ctx.TaskList.Should().NotBeNull();
        ctx.TaskList!.Offset.Should().Be(expected);
    }

    [Then(@"the task list ""items"" should contain at most (\d+) tasks")]
    public void ThenTheTaskListItemsShouldContainAtMost(int max)
    {
        ctx.TaskList.Should().NotBeNull();
        ctx.TaskList!.Items.Count.Should().BeLessThanOrEqualTo(max);
    }

    [Then(@"the task list ""items"" should contain at least (\d+) task")]
    public void ThenTheTaskListItemsShouldContainAtLeast(int min)
    {
        ctx.TaskList.Should().NotBeNull();
        ctx.TaskList!.Items.Count.Should().BeGreaterThanOrEqualTo(min);
    }
}
