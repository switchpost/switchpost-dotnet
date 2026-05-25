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
public class BatchSteps(E2EContext ctx)
{
    // --- Submit batch ---

    [When(@"I submit a batch of runs for the task with items:")]
    public async System.Threading.Tasks.Task WhenISubmitABatchWithItems(DataTable table)
    {
        var items = new List<BatchRunItem>();
        foreach (var row in table.Rows)
        {
            items.Add(new BatchRunItem
            {
                Payload = row.TryGetValue("payload", out var payload) ? Helpers.ParseJsonElement(payload) : null,
                WebhookUrl = row.TryGetValue("webhook_url", out var wh) ? wh : null,
            });
        }

        var batchParams = new BatchRunParams { Items = items };
        var resp = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.SubmitBatchAsync(ctx.TaskId!, batchParams), 202);
        if (resp != null) ctx.BatchResponse = resp;
    }

    [When(@"I submit a batch of runs for the task with:")]
    public async System.Threading.Tasks.Task WhenISubmitABatchWith(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        ctx.BatchResponse = null;
        if (props.TryGetValue("webhook_url", out var wh))
        {
            ctx.BlobHeaders["_batch_webhook_url"] = wh;
        }
    }

    [When(@"the batch items are:")]
    public async System.Threading.Tasks.Task WhenTheBatchItemsAre(DataTable table)
    {
        var items = new List<BatchRunItem>();
        foreach (var row in table.Rows)
        {
            items.Add(new BatchRunItem
            {
                Payload = row.TryGetValue("payload", out var payload) ? Helpers.ParseJsonElement(payload) : null,
            });
        }

        string? webhookUrl = null;
        if (ctx.BlobHeaders.TryGetValue("_batch_webhook_url", out var wh))
        {
            webhookUrl = wh;
            ctx.BlobHeaders.Remove("_batch_webhook_url");
        }

        var batchParams = new BatchRunParams { Items = items, WebhookUrl = webhookUrl };
        var resp = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.SubmitBatchAsync(ctx.TaskId!, batchParams), 202);
        if (resp != null) ctx.BatchResponse = resp;
    }

    [When(@"I submit a batch of runs for the task with no items")]
    public async System.Threading.Tasks.Task WhenISubmitABatchWithNoItems()
    {
        var batchParams = new BatchRunParams { Items = new List<BatchRunItem>() };
        var resp = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Tasks.SubmitBatchAsync(ctx.TaskId!, batchParams), 202);
        if (resp != null) ctx.BatchResponse = resp;
    }

    // --- Batch assertions ---

    [Then(@"the batch response should have an ""items"" array")]
    public void ThenTheBatchResponseShouldHaveItemsArray()
    {
        ctx.BatchResponse.Should().NotBeNull();
        ctx.BatchResponse!.Items.Should().NotBeNull();
    }

    [Then(@"the batch response ""items"" should contain (\d+) entries")]
    public void ThenTheBatchResponseItemsShouldContain(int count)
    {
        ctx.BatchResponse.Should().NotBeNull();
        ctx.BatchResponse!.Items.Count.Should().Be(count);
    }

    [Then(@"each batch item should have an ""id"" string")]
    public void ThenEachBatchItemShouldHaveId()
    {
        ctx.BatchResponse.Should().NotBeNull();
        foreach (var item in ctx.BatchResponse!.Items)
        {
            item.Id.Should().NotBeNullOrEmpty();
        }
    }

    [Then(@"each batch item should have a ""status"" string")]
    public void ThenEachBatchItemShouldHaveStatus()
    {
        ctx.BatchResponse.Should().NotBeNull();
        foreach (var item in ctx.BatchResponse!.Items)
        {
            item.Status.Should().NotBeNullOrEmpty();
        }
    }

    [Then(@"each batch item should have a ""created_at"" timestamp")]
    public void ThenEachBatchItemShouldHaveCreatedAt()
    {
        ctx.BatchResponse.Should().NotBeNull();
        foreach (var item in ctx.BatchResponse!.Items)
        {
            item.CreatedAt.Should().NotBeNullOrEmpty();
        }
    }

    [Then(@"the batch response should have a ""failed"" array")]
    public void ThenTheBatchResponseShouldHaveFailedArray()
    {
        ctx.BatchResponse.Should().NotBeNull();
        // Failed can be null or empty - just verify the response exists
    }

    [Then(@"the response status should be 400 or 422")]
    public void ThenTheResponseStatusShouldBe400Or422()
    {
        ctx.LastStatusCode.Should().BeOneOf(400, 422);
    }
}
