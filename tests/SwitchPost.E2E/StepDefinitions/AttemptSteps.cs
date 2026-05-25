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

using FluentAssertions;
using Reqnroll;
using SwitchPost.Models;
using SwitchPost.Pagination;

namespace SwitchPost.E2E.StepDefinitions;

[Binding]
public class AttemptSteps(E2EContext ctx)
{
    // --- List ---

    [When(@"I list attempts for the run$")]
    public async System.Threading.Tasks.Task WhenIListAttemptsForTheRun()
    {
        var page = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Attempts.ListAsync(ctx.RunId!));
        if (page != null)
        {
            ctx.AttemptList = page;
            if (page.Items.Count > 0)
            {
                ctx.Attempt = page.Items[0];
                ctx.AttemptId = page.Items[0].Id;
            }
        }
    }

    [When(@"I list attempts for the run with limit (\d+)")]
    public async System.Threading.Tasks.Task WhenIListAttemptsWithLimit(int limit)
    {
        var page = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Attempts.ListAsync(ctx.RunId!, new CursorListParams { Limit = limit }));
        if (page != null)
        {
            ctx.AttemptList = page;
            ctx.NextCursor = page.NextCursor;
            if (page.Items.Count > 0)
            {
                ctx.Attempt = page.Items[0];
                ctx.AttemptId = page.Items[0].Id;
            }
        }
    }

    [When(@"I list attempts for the run using the next cursor")]
    public async System.Threading.Tasks.Task WhenIListAttemptsUsingNextCursor()
    {
        ctx.NextCursor.Should().NotBeNull();
        var page = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Attempts.ListAsync(ctx.RunId!, new CursorListParams { After = ctx.NextCursor }));
        if (page != null)
        {
            ctx.AttemptList = page;
            ctx.NextCursor = page.NextCursor;
        }
    }

    // --- Get ---

    [When(@"I get the first attempt by its ID")]
    public async System.Threading.Tasks.Task WhenIGetTheFirstAttemptById()
    {
        ctx.AttemptId.Should().NotBeNull();
        var attempt = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Attempts.GetAsync(ctx.RunId!, ctx.AttemptId!));
        if (attempt != null) ctx.Attempt = attempt;
    }

    [When(@"I get attempt ""([^""]*)"" for run ""([^""]*)""")]
    public async System.Threading.Tasks.Task WhenIGetAttemptForRun(string attemptId, string runId)
    {
        var attempt = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Attempts.GetAsync(runId, attemptId));
        if (attempt != null) ctx.Attempt = attempt;
    }

    // --- Delete tasks used in attempt scenarios ---

    [When(@"I delete the error details task")]
    public async System.Threading.Tasks.Task WhenIDeleteTheErrorDetailsTask()
    {
        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.DeleteAsync(ctx.TaskId!), 204);
        ctx.CreatedTaskIds.Remove(ctx.TaskId!);
    }

    // --- Attempt list assertions ---

    [Then(@"the attempt list should have an ""items"" array")]
    public void ThenTheAttemptListShouldHaveItemsArray()
    {
        ctx.AttemptList.Should().NotBeNull();
        ctx.AttemptList!.Items.Should().NotBeNull();
    }

    [Then(@"the attempt list should have a ""has_more"" boolean")]
    public void ThenTheAttemptListShouldHaveHasMoreBoolean()
    {
        ctx.AttemptList.Should().NotBeNull();
    }

    [Then(@"the attempt list ""items"" should contain at least (\d+) attempt")]
    public void ThenTheAttemptListItemsShouldContainAtLeast(int min)
    {
        ctx.AttemptList.Should().NotBeNull();
        ctx.AttemptList!.Items.Count.Should().BeGreaterThanOrEqualTo(min);
    }

    [Then(@"the attempt list ""items"" should contain at most (\d+) attempt")]
    public void ThenTheAttemptListItemsShouldContainAtMost(int max)
    {
        ctx.AttemptList.Should().NotBeNull();
        ctx.AttemptList!.Items.Count.Should().BeLessThanOrEqualTo(max);
    }

    [Then(@"the attempt list ""has_more"" should be (true|false)")]
    public void ThenTheAttemptListHasMoreShouldBe(bool expected)
    {
        ctx.AttemptList.Should().NotBeNull();
        ctx.AttemptList!.HasMore.Should().Be(expected);
    }

    [Then(@"the attempt list should have a ""next_cursor"" value")]
    public void ThenTheAttemptListShouldHaveNextCursor()
    {
        ctx.AttemptList.Should().NotBeNull();
        ctx.AttemptList!.NextCursor.Should().NotBeNullOrEmpty();
    }

    // --- Attempt assertions ---

    [Then(@"the first attempt should have an ""([^""]*)"" prefixed ID")]
    public void ThenTheFirstAttemptShouldHavePrefixedId(string prefix)
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.Id.Should().StartWith(prefix);
    }

    [Then(@"the first attempt run_id should match the run ID")]
    public void ThenTheFirstAttemptRunIdShouldMatch()
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.RunId.Should().Be(ctx.RunId);
    }

    [Then(@"the first attempt attempt_number should be (\d+)")]
    public void ThenTheFirstAttemptNumberShouldBe(int expected)
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.AttemptNumber.Should().Be(expected);
    }

    [Then(@"the first attempt should have a status")]
    public void ThenTheFirstAttemptShouldHaveStatus()
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.Status.Should().NotBeNullOrEmpty();
    }

    [Then(@"the first attempt should have a scheduled_at timestamp")]
    public void ThenTheFirstAttemptShouldHaveScheduledAt()
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.ScheduledAt.Should().NotBeNullOrEmpty();
    }

    [Then(@"the first attempt should have a created_at timestamp")]
    public void ThenTheFirstAttemptShouldHaveCreatedAt()
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.CreatedAt.Should().NotBeNullOrEmpty();
    }

    [Then(@"the first attempt should have a created_by value")]
    public void ThenTheFirstAttemptShouldHaveCreatedBy()
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.CreatedBy.Should().NotBeNullOrEmpty();
    }

    [Then(@"the attempt ID should match the first attempt")]
    public void ThenTheAttemptIdShouldMatch()
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.Id.Should().Be(ctx.AttemptId);
    }

    [Then(@"the attempt run_id should match the run ID")]
    public void ThenTheAttemptRunIdShouldMatch()
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.RunId.Should().Be(ctx.RunId);
    }

    [Then(@"the attempt attempt_number should be (\d+)")]
    public void ThenTheAttemptNumberShouldBe(int expected)
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.AttemptNumber.Should().Be(expected);
    }

    [Then(@"the attempt should have a started_at timestamp")]
    public void ThenTheAttemptShouldHaveStartedAt()
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.StartedAt.Should().NotBeNullOrEmpty();
    }

    [Then(@"the attempt should have a completed_at timestamp")]
    public void ThenTheAttemptShouldHaveCompletedAt()
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.CompletedAt.Should().NotBeNullOrEmpty();
    }

    [Then(@"the attempt executor_status_code should be present")]
    public void ThenTheAttemptExecutorStatusCodeShouldBePresent()
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.ExecutorStatusCode.Should().NotBeNullOrEmpty();
    }

    [Then(@"the attempt status should be ""([^""]*)""")]
    public void ThenTheAttemptStatusShouldBe(string expected)
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.Status.Should().Be(expected);
    }

    [Then(@"the attempt executor_result should be present")]
    public void ThenTheAttemptExecutorResultShouldBePresent()
    {
        ctx.Attempt.Should().NotBeNull();
        ctx.Attempt!.ExecutorResult.Should().NotBeNull();
    }
}
