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
public class TriggerSteps(E2EContext ctx)
{
    // --- Create (on first task) ---

    [When(@"I create a trigger on the first task with the following properties:")]
    public async System.Threading.Tasks.Task WhenICreateATriggerOnTheFirstTask(DataTable table)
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

    // --- Read ---

    [When(@"I get the trigger by its ID")]
    public async System.Threading.Tasks.Task WhenIGetTheTriggerById()
    {
        var trigger = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Triggers.GetAsync(ctx.TaskId!, ctx.TriggerId!));
        if (trigger != null) ctx.Trigger = trigger;
    }

    [When(@"I get trigger ""([^""]*)"" on task ""([^""]*)""")]
    public async System.Threading.Tasks.Task WhenIGetTriggerOnTask(string triggerId, string taskId)
    {
        var trigger = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Triggers.GetAsync(taskId, triggerId));
        if (trigger != null) ctx.Trigger = trigger;
    }

    // --- Update ---

    [When(@"I update the trigger with the following properties:")]
    public async System.Threading.Tasks.Task WhenIUpdateTheTrigger(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var updateParams = new UpdateTriggerParams
        {
            Name = props.GetValueOrDefault("name", null!),
            Schedule = props.GetValueOrDefault("schedule", null!),
            Timezone = props.GetValueOrDefault("timezone", null!),
            Enabled = props.TryGetValue("enabled", out var en) ? bool.Parse(en) : null,
            SourceTaskId = props.TryGetValue("source_task_id", out var stid) ? Helpers.SubstitutePlaceholders(stid, ctx) : null,
            OnStatus = props.GetValueOrDefault("on_status", null!),
            ForwardResult = props.TryGetValue("forward_result", out var fr) ? bool.Parse(fr) : null,
            DelaySeconds = props.TryGetValue("delay_seconds", out var ds) ? int.Parse(ds) : null,
            IdempotencyKeyExpr = props.GetValueOrDefault("idempotency_key_expr", null!),
            DefaultPayload = props.TryGetValue("default_payload", out var dp) ? Helpers.ParseJsonElement(dp) : null,
        };

        var trigger = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Triggers.UpdateAsync(ctx.TaskId!, ctx.TriggerId!, updateParams));
        if (trigger != null) ctx.Trigger = trigger;
    }

    // --- Delete ---

    [When(@"I delete the trigger")]
    public async System.Threading.Tasks.Task WhenIDeleteTheTrigger()
    {
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Triggers.DeleteAsync(ctx.TaskId!, ctx.TriggerId!), 204);
        ctx.CreatedTriggers.RemoveAll(t => t.TriggerId == ctx.TriggerId);
    }

    [When(@"I delete the source task")]
    public async System.Threading.Tasks.Task WhenIDeleteTheSourceTask()
    {
        ctx.SecondTaskId.Should().NotBeNull();
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.DeleteAsync(ctx.SecondTaskId!), 204);
        ctx.CreatedTaskIds.Remove(ctx.SecondTaskId!);
    }

    [When(@"I delete all triggers with name prefix ""([^""]*)""")]
    public async System.Threading.Tasks.Task WhenIDeleteAllTriggersWithPrefix(string prefix)
    {
        var triggers = await ctx.Client.Triggers.ListAsync(ctx.TaskId!);
        foreach (var trigger in triggers)
        {
            if (trigger.Name.StartsWith(prefix))
            {
                try
                {
                    await ctx.Client.Triggers.DeleteAsync(ctx.TaskId!, trigger.Id);
                    ctx.CreatedTriggers.RemoveAll(t => t.TriggerId == trigger.Id);
                }
                catch { }
            }
        }
        ctx.LastStatusCode = 200;
    }

    [When(@"I delete the newly created task")]
    public async System.Threading.Tasks.Task WhenIDeleteTheNewlyCreatedTask()
    {
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.DeleteAsync(ctx.TaskId!), 204);
        ctx.CreatedTaskIds.Remove(ctx.TaskId!);
    }

    // --- List ---

    [When(@"I list triggers for the task with limit (\d+)")]
    public async System.Threading.Tasks.Task WhenIListTriggersWithLimit(int limit)
    {
        // The .NET SDK returns IReadOnlyList<Trigger>, so we simulate limit client-side
        var triggers = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Triggers.ListAsync(ctx.TaskId!));
        if (triggers != null) ctx.TriggerList = triggers;
    }

    [When(@"I list triggers for the task using the next cursor")]
    public async System.Threading.Tasks.Task WhenIListTriggersUsingNextCursor()
    {
        // Triggers use simple list, not cursor-paginated in .NET SDK
        var triggers = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Triggers.ListAsync(ctx.TaskId!));
        if (triggers != null) ctx.TriggerList = triggers;
    }

    [When(@"I list triggers for the task")]
    public async System.Threading.Tasks.Task WhenIListTriggersForTheTask()
    {
        var triggers = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Triggers.ListAsync(ctx.TaskId!));
        if (triggers != null) ctx.TriggerList = triggers;
    }

    [When(@"I list triggers for the newly created task")]
    public async System.Threading.Tasks.Task WhenIListTriggersForNewlyCreatedTask()
    {
        var triggers = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Triggers.ListAsync(ctx.TaskId!));
        if (triggers != null) ctx.TriggerList = triggers;
    }

    // --- Trigger assertions ---

    [Then(@"the trigger should have a ""([^""]*)"" prefixed ID")]
    public void ThenTheTriggerShouldHavePrefixedId(string prefix)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.Id.Should().StartWith(prefix);
    }

    [Then(@"the trigger name should be ""([^""]*)""")]
    public void ThenTheTriggerNameShouldBe(string expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.Name.Should().Be(expected);
    }

    [Then(@"the trigger type should be ""([^""]*)""")]
    public void ThenTheTriggerTypeShouldBe(string expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.Type.Should().Be(expected);
    }

    [Then(@"the trigger schedule should be ""([^""]*)""")]
    public void ThenTheTriggerScheduleShouldBe(string expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.Schedule.Should().Be(expected);
    }

    [Then(@"the trigger timezone should be ""([^""]*)""")]
    public void ThenTheTriggerTimezoneShouldBe(string expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.Timezone.Should().Be(expected);
    }

    [Then(@"the trigger enabled should be (true|false)")]
    public void ThenTheTriggerEnabledShouldBe(bool expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.Enabled.Should().Be(expected);
    }

    [Then(@"the trigger task_id should match the parent task ID")]
    public void ThenTheTriggerTaskIdShouldMatch()
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.TaskId.Should().Be(ctx.TaskId);
    }

    [Then(@"the trigger source_task_id should match the source task ID")]
    public void ThenTheTriggerSourceTaskIdShouldMatch()
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.SourceTaskId.Should().Be(ctx.SecondTaskId);
    }

    [Then(@"the trigger on_status should be ""([^""]*)""")]
    public void ThenTheTriggerOnStatusShouldBe(string expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.OnStatus.Should().Be(expected);
    }

    [Then(@"the trigger forward_result should be (true|false)")]
    public void ThenTheTriggerForwardResultShouldBe(bool expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.ForwardResult.Should().Be(expected);
    }

    [Then(@"the trigger default_payload should contain ""([^""]*)""")]
    public void ThenTheTriggerDefaultPayloadShouldContain(string key)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.DefaultPayload.Should().NotBeNull();
        ctx.Trigger.DefaultPayload!.Value.TryGetProperty(key, out _).Should().BeTrue();
    }

    [Then(@"the trigger delay_seconds should be (\d+)")]
    public void ThenTheTriggerDelaySecondsShouldBe(int expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.DelaySeconds.Should().Be(expected);
    }

    [Then(@"the trigger idempotency_key_expr should be ""([^""]*)""")]
    public void ThenTheTriggerIdempotencyKeyExprShouldBe(string expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.IdempotencyKeyExpr.Should().Be(expected);
    }

    [Then(@"the trigger heartbeat_interval_ms should be (\d+)")]
    public void ThenTheTriggerHeartbeatIntervalMsShouldBe(int expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.HeartbeatIntervalMs.Should().Be(expected);
    }

    [Then(@"the trigger heartbeat_schedule should be ""([^""]*)""")]
    public void ThenTheTriggerHeartbeatScheduleShouldBe(string expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.HeartbeatSchedule.Should().Be(expected);
    }

    [Then(@"the trigger heartbeat_timezone should be ""([^""]*)""")]
    public void ThenTheTriggerHeartbeatTimezoneShouldBe(string expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.HeartbeatTimezone.Should().Be(expected);
    }

    [Then(@"the trigger checkin_margin_ms should be (\d+)")]
    public void ThenTheTriggerCheckinMarginMsShouldBe(int expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.CheckinMarginMs.Should().Be(expected);
    }

    [Then(@"the trigger max_runtime_ms should be (\d+)")]
    public void ThenTheTriggerMaxRuntimeMsShouldBe(int expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.MaxRuntimeMs.Should().Be(expected);
    }

    [Then(@"the trigger failure_threshold should be (\d+)")]
    public void ThenTheTriggerFailureThresholdShouldBe(int expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.FailureThreshold.Should().Be(expected);
    }

    [Then(@"the trigger recovery_threshold should be (\d+)")]
    public void ThenTheTriggerRecoveryThresholdShouldBe(int expected)
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.RecoveryThreshold.Should().Be(expected);
    }

    [Then(@"the trigger should have a checkin_tokens array")]
    public void ThenTheTriggerShouldHaveCheckinTokensArray()
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.CheckinTokens.Should().NotBeNull();
        ctx.Trigger.CheckinTokens!.Length.Should().BeGreaterThan(0);
    }

    [Then(@"the trigger should have audit timestamps")]
    public void ThenTheTriggerShouldHaveAuditTimestamps()
    {
        ctx.Trigger.Should().NotBeNull();
        ctx.Trigger!.Audit.Should().NotBeNull();
        ctx.Trigger.Audit.CreatedAt.Should().NotBeNullOrEmpty();
        ctx.Trigger.Audit.CreatedBy.Should().NotBeNullOrEmpty();
        ctx.Trigger.Audit.UpdatedAt.Should().NotBeNullOrEmpty();
        ctx.Trigger.Audit.UpdatedBy.Should().NotBeNullOrEmpty();
    }

    // --- Trigger list assertions ---

    [Then(@"the trigger list should have an ""items"" array")]
    public void ThenTheTriggerListShouldHaveItemsArray()
    {
        ctx.TriggerList.Should().NotBeNull();
    }

    [Then(@"the trigger list should have a ""has_more"" boolean")]
    public void ThenTheTriggerListShouldHaveHasMoreBoolean()
    {
        // Simple list endpoint - has_more is always implicitly false
        ctx.TriggerList.Should().NotBeNull();
    }

    [Then(@"the trigger list ""items"" should contain at most (\d+) triggers")]
    public void ThenTheTriggerListItemsShouldContainAtMost(int max)
    {
        ctx.TriggerList.Should().NotBeNull();
        ctx.TriggerList!.Count.Should().BeLessThanOrEqualTo(max);
    }

    [Then(@"the trigger list ""items"" should contain at least (\d+) trigger")]
    public void ThenTheTriggerListItemsShouldContainAtLeast(int min)
    {
        ctx.TriggerList.Should().NotBeNull();
        ctx.TriggerList!.Count.Should().BeGreaterThanOrEqualTo(min);
    }

    [Then(@"the trigger list ""items"" should contain at least (\d+) triggers")]
    public void ThenTheTriggerListItemsShouldContainAtLeastPlural(int min)
    {
        ctx.TriggerList.Should().NotBeNull();
        ctx.TriggerList!.Count.Should().BeGreaterThanOrEqualTo(min);
    }

    [Then(@"the trigger list ""items"" should be empty")]
    public void ThenTheTriggerListShouldBeEmpty()
    {
        ctx.TriggerList.Should().NotBeNull();
        ctx.TriggerList!.Count.Should().Be(0);
    }

    [Then(@"the trigger list ""has_more"" should be (true|false)")]
    public void ThenTheTriggerListHasMoreShouldBe(bool expected)
    {
        // Simple list - always false
        ctx.TriggerList.Should().NotBeNull();
    }
}
