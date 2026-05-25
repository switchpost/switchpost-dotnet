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

namespace SwitchPost.E2E.StepDefinitions;

[Binding]
public class AdminSteps(E2EContext ctx)
{
    // --- Create tenant ---

    [When(@"I create a tenant with the following properties:")]
    public async System.Threading.Tasks.Task WhenICreateATenant(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var createParams = new CreateTenantParams
        {
            Name = props["name"],
            DisplayName = props["display_name"],
        };

        var resp = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Admin.CreateTenantAsync(createParams), 201);
        if (resp != null)
        {
            ctx.TenantResponse = resp;
            ctx.ReturnedApiKey = resp.ApiKey;
        }
    }

    [When(@"I attempt to create a tenant with the following properties:")]
    public async System.Threading.Tasks.Task WhenIAttemptToCreateATenant(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var createParams = new CreateTenantParams
        {
            Name = props["name"],
            DisplayName = props["display_name"],
        };

        await Helpers.SafeCallAsync(ctx, () => ctx.Client.Admin.CreateTenantAsync(createParams), 201);
    }

    // --- System settings ---

    [When(@"I get the system settings")]
    public async System.Threading.Tasks.Task WhenIGetTheSystemSettings()
    {
        var settings = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Admin.GetSettingsAsync());
        if (settings != null) ctx.SystemSettings = settings;
    }

    [When(@"I attempt to get the system settings")]
    public async System.Threading.Tasks.Task WhenIAttemptToGetTheSystemSettings()
    {
        var settings = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Admin.GetSettingsAsync());
        if (settings != null) ctx.SystemSettings = settings;
    }

    [Then(@"I save the current system settings")]
    public void ThenISaveTheCurrentSystemSettings()
    {
        ctx.SystemSettings.Should().NotBeNull();
        ctx.SavedSystemSettings = ctx.SystemSettings;
    }

    [When(@"I update the system settings with the following properties:")]
    public async System.Threading.Tasks.Task WhenIUpdateTheSystemSettings(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        ctx.SystemSettings.Should().NotBeNull();

        var current = ctx.SystemSettings!;
        var updated = current;

        if (props.TryGetValue("max_tasks_per_tenant", out var mtpt)) updated = updated with { MaxTasksPerTenant = int.Parse(mtpt) };
        if (props.TryGetValue("max_concurrent_runs_per_tenant", out var mcrpt)) updated = updated with { MaxConcurrentRunsPerTenant = int.Parse(mcrpt) };
        if (props.TryGetValue("default_worker_concurrency", out var dwc)) updated = updated with { DefaultWorkerConcurrency = int.Parse(dwc) };
        if (props.TryGetValue("run_archival_batch_size", out var rabs)) updated = updated with { RunArchivalBatchSize = int.Parse(rabs) };
        if (props.TryGetValue("run_archival_after_days", out var raad)) updated = updated with { RunArchivalAfterDays = int.Parse(raad) };

        var settings = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Admin.UpdateSettingsAsync(updated));
        if (settings != null) ctx.SystemSettings = settings;
    }

    [When(@"I restore the original system settings")]
    public async System.Threading.Tasks.Task WhenIRestoreOriginalSystemSettings()
    {
        ctx.SavedSystemSettings.Should().NotBeNull();
        var settings = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Admin.UpdateSettingsAsync(ctx.SavedSystemSettings!));
        if (settings != null) ctx.SystemSettings = settings;
    }

    // --- Tenant assertions ---

    [Then(@"the response should include a ""tenant"" object")]
    public void ThenResponseShouldIncludeTenantObject()
    {
        ctx.TenantResponse.Should().NotBeNull();
        ctx.TenantResponse!.Tenant.Should().NotBeNull();
    }

    [Then(@"the tenant should have an ID")]
    public void ThenTheTenantShouldHaveAnId()
    {
        ctx.TenantResponse.Should().NotBeNull();
        ctx.TenantResponse!.Tenant.Id.Should().NotBeNullOrEmpty();
    }

    [Then(@"the tenant name should be ""([^""]*)""")]
    public void ThenTheTenantNameShouldBe(string expected)
    {
        ctx.TenantResponse.Should().NotBeNull();
        ctx.TenantResponse!.Tenant.Name.Should().Be(expected);
    }

    [Then(@"the tenant display_name should be ""([^""]*)""")]
    public void ThenTheTenantDisplayNameShouldBe(string expected)
    {
        ctx.TenantResponse.Should().NotBeNull();
        ctx.TenantResponse!.Tenant.DisplayName.Should().Be(expected);
    }

    [Then(@"the tenant should have audit timestamps")]
    public void ThenTheTenantShouldHaveAuditTimestamps()
    {
        ctx.TenantResponse.Should().NotBeNull();
        ctx.TenantResponse!.Tenant.Audit.Should().NotBeNull();
        ctx.TenantResponse.Tenant.Audit.CreatedAt.Should().NotBeNullOrEmpty();
    }

    [Then(@"the response should include a ""principal_id"" string")]
    public void ThenResponseShouldIncludePrincipalIdString()
    {
        ctx.TenantResponse.Should().NotBeNull();
        ctx.TenantResponse!.PrincipalId.Should().NotBeNullOrEmpty();
    }

    // --- System settings assertions ---

    [Then(@"the system settings should have a ""max_tasks_per_tenant"" integer")]
    public void ThenSystemSettingsShouldHaveMaxTasksPerTenant()
    {
        ctx.SystemSettings.Should().NotBeNull();
        ctx.SystemSettings!.MaxTasksPerTenant.Should().BeGreaterThan(0);
    }

    [Then(@"the system settings should have a ""max_concurrent_runs_per_tenant"" integer")]
    public void ThenSystemSettingsShouldHaveMaxConcurrentRunsPerTenant()
    {
        ctx.SystemSettings.Should().NotBeNull();
        ctx.SystemSettings!.MaxConcurrentRunsPerTenant.Should().BeGreaterThan(0);
    }

    [Then(@"the system settings should have a ""default_worker_concurrency"" integer")]
    public void ThenSystemSettingsShouldHaveDefaultWorkerConcurrency()
    {
        ctx.SystemSettings.Should().NotBeNull();
        ctx.SystemSettings!.DefaultWorkerConcurrency.Should().BeGreaterThan(0);
    }

    [Then(@"the system settings should have a ""run_archival_batch_size"" integer")]
    public void ThenSystemSettingsShouldHaveRunArchivalBatchSize()
    {
        ctx.SystemSettings.Should().NotBeNull();
        ctx.SystemSettings!.RunArchivalBatchSize.Should().BeGreaterThan(0);
    }

    [Then(@"the system settings should have a ""run_archival_after_days"" value or null")]
    public void ThenSystemSettingsShouldHaveRunArchivalAfterDaysOrNull()
    {
        ctx.SystemSettings.Should().NotBeNull();
        // Can be null or int - just verify settings loaded
    }

    [Then(@"the system settings max_tasks_per_tenant should be (\d+)")]
    public void ThenSystemSettingsMaxTasksPerTenantShouldBe(int expected)
    {
        ctx.SystemSettings.Should().NotBeNull();
        ctx.SystemSettings!.MaxTasksPerTenant.Should().Be(expected);
    }

    [Then(@"the system settings max_concurrent_runs_per_tenant should be (\d+)")]
    public void ThenSystemSettingsMaxConcurrentRunsPerTenantShouldBe(int expected)
    {
        ctx.SystemSettings.Should().NotBeNull();
        ctx.SystemSettings!.MaxConcurrentRunsPerTenant.Should().Be(expected);
    }

    [Then(@"the system settings default_worker_concurrency should be (\d+)")]
    public void ThenSystemSettingsDefaultWorkerConcurrencyShouldBe(int expected)
    {
        ctx.SystemSettings.Should().NotBeNull();
        ctx.SystemSettings!.DefaultWorkerConcurrency.Should().Be(expected);
    }

    [Then(@"the system settings run_archival_batch_size should be (\d+)")]
    public void ThenSystemSettingsRunArchivalBatchSizeShouldBe(int expected)
    {
        ctx.SystemSettings.Should().NotBeNull();
        ctx.SystemSettings!.RunArchivalBatchSize.Should().Be(expected);
    }

    [Then(@"the system settings run_archival_after_days should be (\d+)")]
    public void ThenSystemSettingsRunArchivalAfterDaysShouldBe(int expected)
    {
        ctx.SystemSettings.Should().NotBeNull();
        ctx.SystemSettings!.RunArchivalAfterDays.Should().Be(expected);
    }
}
