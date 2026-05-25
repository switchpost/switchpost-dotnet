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
public class SettingsSteps(E2EContext ctx)
{
    // --- Get ---

    [When(@"I get the tenant settings")]
    public async System.Threading.Tasks.Task WhenIGetTheTenantSettings()
    {
        var settings = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Settings.GetAsync());
        if (settings != null) ctx.Settings = settings;
    }

    // --- Save ---

    [Then(@"I save the current settings")]
    public void ThenISaveTheCurrentSettings()
    {
        ctx.Settings.Should().NotBeNull();
        ctx.SavedSettings = ctx.Settings;
    }

    // --- Update ---

    [When(@"I update the tenant settings with the following properties:")]
    public async System.Threading.Tasks.Task WhenIUpdateTheTenantSettings(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        ctx.Settings.Should().NotBeNull();

        var current = ctx.Settings!;
        var updated = current;

        if (props.TryGetValue("default_max_attempts", out var dma)) updated = updated with { DefaultMaxAttempts = int.Parse(dma) };
        if (props.TryGetValue("default_initial_delay_ms", out var didm)) updated = updated with { DefaultInitialDelayMs = int.Parse(didm) };
        if (props.TryGetValue("api_rate_limit_per_minute", out var arlpm)) updated = updated with { ApiRateLimitPerMinute = int.Parse(arlpm) };
        if (props.TryGetValue("api_rate_limit_burst_size", out var arlbs)) updated = updated with { ApiRateLimitBurstSize = int.Parse(arlbs) };
        if (props.TryGetValue("max_batch_size", out var mbs)) updated = updated with { MaxBatchSize = int.Parse(mbs) };
        if (props.TryGetValue("default_priority", out var dp)) updated = updated with { DefaultPriority = int.Parse(dp) };
        if (props.TryGetValue("oauth_auto_provisioning", out var oap)) updated = updated with { OauthAutoProvisioning = bool.Parse(oap) };
        if (props.TryGetValue("default_result_ttl_seconds", out var drts)) updated = updated with { DefaultResultTtlSeconds = int.Parse(drts) };
        if (props.TryGetValue("webhook_allowed_domains", out var wad))
        {
            var domains = JsonDocument.Parse(wad).RootElement.EnumerateArray().Select(e => e.GetString()!).ToArray();
            updated = updated with { WebhookAllowedDomains = domains };
        }

        var settings = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Settings.UpdateAsync(updated));
        if (settings != null) ctx.Settings = settings;
    }

    [When(@"I update the tenant settings with the saved settings")]
    public async System.Threading.Tasks.Task WhenIUpdateWithSavedSettings()
    {
        ctx.SavedSettings.Should().NotBeNull();
        var settings = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Settings.UpdateAsync(ctx.SavedSettings!));
        if (settings != null) ctx.Settings = settings;
    }

    // --- Restore ---

    [When(@"I restore the original tenant settings")]
    public async System.Threading.Tasks.Task WhenIRestoreOriginalSettings()
    {
        ctx.SavedSettings.Should().NotBeNull();
        var settings = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Settings.UpdateAsync(ctx.SavedSettings!));
        if (settings != null) ctx.Settings = settings;
    }

    // --- Settings assertions ---

    [Then(@"the settings should have a ""version"" integer")]
    public void ThenTheSettingsShouldHaveVersionInteger()
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.Version.Should().BeGreaterThanOrEqualTo(0);
    }

    [Then(@"the settings should have a ""default_max_attempts"" integer")]
    public void ThenTheSettingsShouldHaveDefaultMaxAttempts()
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.DefaultMaxAttempts.Should().BeGreaterThan(0);
    }

    [Then(@"the settings should have a ""default_initial_delay_ms"" integer")]
    public void ThenTheSettingsShouldHaveDefaultInitialDelayMs()
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.DefaultInitialDelayMs.Should().BeGreaterThan(0);
    }

    [Then(@"the settings should have a ""webhook_allowed_domains"" value")]
    public void ThenTheSettingsShouldHaveWebhookAllowedDomains()
    {
        ctx.Settings.Should().NotBeNull();
        // Can be null or array - just verify settings loaded
    }

    [Then(@"the settings should have an ""oauth_auto_provisioning"" boolean")]
    public void ThenTheSettingsShouldHaveOauthAutoProvisioning()
    {
        ctx.Settings.Should().NotBeNull();
        // Boolean always has a value
    }

    [Then(@"the settings should have an ""api_rate_limit_per_minute"" integer")]
    public void ThenTheSettingsShouldHaveApiRateLimitPerMinute()
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.ApiRateLimitPerMinute.Should().BeGreaterThan(0);
    }

    [Then(@"the settings should have an ""api_rate_limit_burst_size"" integer")]
    public void ThenTheSettingsShouldHaveApiRateLimitBurstSize()
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.ApiRateLimitBurstSize.Should().BeGreaterThan(0);
    }

    [Then(@"the settings should have a ""max_batch_size"" integer")]
    public void ThenTheSettingsShouldHaveMaxBatchSize()
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.MaxBatchSize.Should().BeGreaterThan(0);
    }

    [Then(@"the settings should have a ""default_priority"" integer")]
    public void ThenTheSettingsShouldHaveDefaultPriority()
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.DefaultPriority.Should().BeGreaterThanOrEqualTo(0);
    }

    [Then(@"the settings default_max_attempts should be (\d+)")]
    public void ThenTheSettingsDefaultMaxAttemptsShouldBe(int expected)
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.DefaultMaxAttempts.Should().Be(expected);
    }

    [Then(@"the settings default_initial_delay_ms should be (\d+)")]
    public void ThenTheSettingsDefaultInitialDelayMsShouldBe(int expected)
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.DefaultInitialDelayMs.Should().Be(expected);
    }

    [Then(@"the settings api_rate_limit_per_minute should be (\d+)")]
    public void ThenTheSettingsApiRateLimitPerMinuteShouldBe(int expected)
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.ApiRateLimitPerMinute.Should().Be(expected);
    }

    [Then(@"the settings api_rate_limit_burst_size should be (\d+)")]
    public void ThenTheSettingsApiRateLimitBurstSizeShouldBe(int expected)
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.ApiRateLimitBurstSize.Should().Be(expected);
    }

    [Then(@"the settings max_batch_size should be (\d+)")]
    public void ThenTheSettingsMaxBatchSizeShouldBe(int expected)
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.MaxBatchSize.Should().Be(expected);
    }

    [Then(@"the settings default_priority should be (\d+)")]
    public void ThenTheSettingsDefaultPriorityShouldBe(int expected)
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.DefaultPriority.Should().Be(expected);
    }

    [Then(@"the settings oauth_auto_provisioning should be (true|false)")]
    public void ThenTheSettingsOauthAutoProvisioningShouldBe(bool expected)
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.OauthAutoProvisioning.Should().Be(expected);
    }

    [Then(@"the settings default_result_ttl_seconds should be (\d+)")]
    public void ThenTheSettingsDefaultResultTtlSecondsShouldBe(int expected)
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.DefaultResultTtlSeconds.Should().Be(expected);
    }

    [Then(@"the settings webhook_allowed_domains should contain ""([^""]*)""")]
    public void ThenTheSettingsWebhookAllowedDomainsShouldContain(string domain)
    {
        ctx.Settings.Should().NotBeNull();
        ctx.Settings!.WebhookAllowedDomains.Should().NotBeNull();
        ctx.Settings.WebhookAllowedDomains.Should().Contain(domain);
    }

    [Then(@"the settings should match the saved settings")]
    public void ThenTheSettingsShouldMatchSaved()
    {
        ctx.Settings.Should().NotBeNull();
        ctx.SavedSettings.Should().NotBeNull();
        ctx.Settings!.DefaultMaxAttempts.Should().Be(ctx.SavedSettings!.DefaultMaxAttempts);
        ctx.Settings.DefaultInitialDelayMs.Should().Be(ctx.SavedSettings.DefaultInitialDelayMs);
        ctx.Settings.ApiRateLimitPerMinute.Should().Be(ctx.SavedSettings.ApiRateLimitPerMinute);
        ctx.Settings.MaxBatchSize.Should().Be(ctx.SavedSettings.MaxBatchSize);
    }
}
