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

using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Reqnroll;
using SwitchPost.Models;

namespace SwitchPost.E2E.StepDefinitions;

[Binding]
public class HeartbeatSteps(E2EContext ctx)
{
    private string? _savedToken;
    private string? _revokedToken;
    private readonly HttpClient _httpClient = new();

    // --- Given heartbeat trigger ---

    [Given(@"a heartbeat trigger exists on the task with the following properties:")]
    public async System.Threading.Tasks.Task GivenAHeartbeatTriggerExists(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var createParams = new CreateTriggerParams
        {
            Name = props.GetValueOrDefault("name", "e2e-heartbeat"),
            Type = props.GetValueOrDefault("type", "heartbeat"),
            HeartbeatIntervalMs = props.TryGetValue("heartbeat_interval_ms", out var hims) ? int.Parse(hims) : null,
            HeartbeatSchedule = props.GetValueOrDefault("heartbeat_schedule", null!),
            HeartbeatTimezone = props.GetValueOrDefault("heartbeat_timezone", null!),
            CheckinMarginMs = props.TryGetValue("checkin_margin_ms", out var cms) ? int.Parse(cms) : null,
            MaxRuntimeMs = props.TryGetValue("max_runtime_ms", out var mrms) ? int.Parse(mrms) : null,
            FailureThreshold = props.TryGetValue("failure_threshold", out var ft) ? int.Parse(ft) : null,
            RecoveryThreshold = props.TryGetValue("recovery_threshold", out var rt) ? int.Parse(rt) : null,
        };

        var trigger = await Helpers.SafeCallAsync(ctx, () => ctx.Client.Triggers.CreateAsync(ctx.TaskId!, createParams), 201);
        if (trigger != null)
        {
            ctx.Trigger = trigger;
            ctx.TriggerId = trigger.Id;
            ctx.CreatedTriggers.Add((ctx.TaskId!, trigger.Id));
            ctx.CheckinTokens = trigger.CheckinTokens;
            if (trigger.CheckinTokens is { Length: > 0 })
                ctx.CurrentToken = trigger.CheckinTokens[0];
        }
    }

    [Given(@"the trigger has check-in tokens")]
    public void GivenTheTriggerHasCheckinTokens()
    {
        ctx.CheckinTokens.Should().NotBeNull();
        ctx.CheckinTokens!.Length.Should().BeGreaterThan(0);
        ctx.CurrentToken.Should().NotBeNullOrEmpty();
    }

    [Given(@"I save the first check-in token")]
    public void GivenISaveTheFirstCheckinToken()
    {
        ctx.CurrentToken.Should().NotBeNull();
        _savedToken = ctx.CurrentToken;
    }

    // --- Authenticated check-in ---

    [When(@"I check in on the trigger with:")]
    public async System.Threading.Tasks.Task WhenICheckinOnTheTrigger(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";
        var apiKey = Environment.GetEnvironmentVariable("SWITCHPOST_API_KEY") ?? "";

        var body = new Dictionary<string, object>();
        if (props.TryGetValue("status", out var status)) body["status"] = status;
        if (props.TryGetValue("payload", out var payload)) body["payload"] = JsonDocument.Parse(payload).RootElement;

        var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/v1/tasks/{ctx.TaskId}/triggers/{ctx.TriggerId}/checkin");
        request.Headers.Add("X-API-Key", apiKey);
        request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);
        ctx.LastStatusCode = (int)response.StatusCode;

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            ctx.HeartbeatState = json;
        }
    }

    // --- Token-based check-in ---

    [When(@"I check in using the token with:")]
    public async System.Threading.Tasks.Task WhenICheckinUsingToken(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";

        var body = new Dictionary<string, object>();
        if (props.TryGetValue("status", out var status)) body["status"] = status;
        if (props.TryGetValue("payload", out var payload)) body["payload"] = JsonDocument.Parse(payload).RootElement;

        var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/v1/checkin/{ctx.CurrentToken}");
        request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);
        ctx.LastStatusCode = (int)response.StatusCode;

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            ctx.HeartbeatState = json;
        }
    }

    [When(@"I check in using the new token with:")]
    public async System.Threading.Tasks.Task WhenICheckinUsingNewToken(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";

        var body = new Dictionary<string, object>();
        if (props.TryGetValue("status", out var status)) body["status"] = status;

        var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/v1/checkin/{ctx.RotatedToken}");
        request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);
        ctx.LastStatusCode = (int)response.StatusCode;
    }

    [When(@"I check in using the revoked token with:")]
    public async System.Threading.Tasks.Task WhenICheckinUsingRevokedToken(DataTable table)
    {
        var props = Helpers.ParseTable(table);
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";

        var body = new Dictionary<string, object>();
        if (props.TryGetValue("status", out var status)) body["status"] = status;

        _revokedToken.Should().NotBeNull();
        var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/v1/checkin/{_revokedToken}");
        request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);
        ctx.LastStatusCode = (int)response.StatusCode;
    }

    // --- Get heartbeat state ---

    [When(@"I get the heartbeat state for the trigger")]
    public async System.Threading.Tasks.Task WhenIGetTheHeartbeatState()
    {
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";
        var apiKey = Environment.GetEnvironmentVariable("SWITCHPOST_API_KEY") ?? "";

        var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/api/v1/tasks/{ctx.TaskId}/triggers/{ctx.TriggerId}/heartbeat");
        request.Headers.Add("X-API-Key", apiKey);

        var response = await _httpClient.SendAsync(request);
        ctx.LastStatusCode = (int)response.StatusCode;

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            ctx.HeartbeatState = json;
        }
    }

    // --- Rotate token ---

    [When(@"I rotate the check-in token for the trigger$")]
    public async System.Threading.Tasks.Task WhenIRotateTheCheckinToken()
    {
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";
        var apiKey = Environment.GetEnvironmentVariable("SWITCHPOST_API_KEY") ?? "";

        var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/v1/tasks/{ctx.TaskId}/triggers/{ctx.TriggerId}/checkin-tokens/rotate");
        request.Headers.Add("X-API-Key", apiKey);
        request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);
        ctx.LastStatusCode = (int)response.StatusCode;

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            ctx.HeartbeatState = json;
            if (json.TryGetProperty("token", out var tokenProp))
            {
                ctx.RotatedToken = tokenProp.GetString();
            }
        }
    }

    [When(@"I rotate the check-in token for the trigger revoking the previous token")]
    public async System.Threading.Tasks.Task WhenIRotateTheCheckinTokenRevokingPrevious()
    {
        _revokedToken = ctx.RotatedToken;
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";
        var apiKey = Environment.GetEnvironmentVariable("SWITCHPOST_API_KEY") ?? "";

        var body = new Dictionary<string, object> { ["revoke_previous"] = true };
        var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/v1/tasks/{ctx.TaskId}/triggers/{ctx.TriggerId}/checkin-tokens/rotate");
        request.Headers.Add("X-API-Key", apiKey);
        request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);
        ctx.LastStatusCode = (int)response.StatusCode;

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            ctx.HeartbeatState = json;
            if (json.TryGetProperty("token", out var tokenProp))
            {
                ctx.RotatedToken = tokenProp.GetString();
            }
        }
    }

    // --- Heartbeat assertions ---

    [Then(@"the response ok should be (true|false)")]
    public void ThenTheResponseOkShouldBe(bool expected)
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.TryGetProperty("ok", out var ok).Should().BeTrue();
        ok.GetBoolean().Should().Be(expected);
    }

    [Then(@"the heartbeat state trigger_id should match the trigger ID")]
    public void ThenTheHeartbeatStateTriggerIdShouldMatch()
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.GetProperty("trigger_id").GetString().Should().Be(ctx.TriggerId);
    }

    [Then(@"the heartbeat state current_status should be ""([^""]*)""")]
    public void ThenTheHeartbeatStateCurrentStatusShouldBe(string expected)
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.GetProperty("current_status").GetString().Should().Be(expected);
    }

    [Then(@"the heartbeat state last_checkin_at should be present")]
    public void ThenTheHeartbeatStateLastCheckinAtShouldBePresent()
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.TryGetProperty("last_checkin_at", out var prop).Should().BeTrue();
        prop.GetString().Should().NotBeNullOrEmpty();
    }

    [Then(@"the heartbeat state last_checkin_status should be ""([^""]*)""")]
    public void ThenTheHeartbeatStateLastCheckinStatusShouldBe(string expected)
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.GetProperty("last_checkin_status").GetString().Should().Be(expected);
    }

    [Then(@"the heartbeat state consecutive_successes should be at least (\d+)")]
    public void ThenTheHeartbeatStateConsecutiveSuccessesShouldBeAtLeast(int min)
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.GetProperty("consecutive_successes").GetInt32().Should().BeGreaterThanOrEqualTo(min);
    }

    [Then(@"the heartbeat state consecutive_successes should be (\d+)")]
    public void ThenTheHeartbeatStateConsecutiveSuccessesShouldBe(int expected)
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.GetProperty("consecutive_successes").GetInt32().Should().Be(expected);
    }

    [Then(@"the heartbeat state consecutive_failures should be at least (\d+)")]
    public void ThenTheHeartbeatStateConsecutiveFailuresShouldBeAtLeast(int min)
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.GetProperty("consecutive_failures").GetInt32().Should().BeGreaterThanOrEqualTo(min);
    }

    [Then(@"the heartbeat state consecutive_failures should be (\d+)")]
    public void ThenTheHeartbeatStateConsecutiveFailuresShouldBe(int expected)
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.GetProperty("consecutive_failures").GetInt32().Should().Be(expected);
    }

    [Then(@"the heartbeat state should have a version integer")]
    public void ThenTheHeartbeatStateShouldHaveVersion()
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.TryGetProperty("version", out var v).Should().BeTrue();
        v.ValueKind.Should().Be(JsonValueKind.Number);
    }

    [Then(@"the heartbeat state should have an updated_at timestamp")]
    public void ThenTheHeartbeatStateShouldHaveUpdatedAt()
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.TryGetProperty("updated_at", out var prop).Should().BeTrue();
        prop.GetString().Should().NotBeNullOrEmpty();
    }

    [Then(@"the heartbeat state next_expected_by should be a timestamp")]
    public void ThenTheHeartbeatStateNextExpectedByShouldBeTimestamp()
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.TryGetProperty("next_expected_by", out var prop).Should().BeTrue();
        prop.GetString().Should().NotBeNullOrEmpty();
    }

    [Then(@"the heartbeat state in_progress_since should be present")]
    public void ThenTheHeartbeatStateInProgressSinceShouldBePresent()
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.TryGetProperty("in_progress_since", out var prop).Should().BeTrue();
        prop.GetString().Should().NotBeNullOrEmpty();
    }

    [Then(@"the heartbeat state last_checkin_payload should contain ""([^""]*)""")]
    public void ThenTheHeartbeatStateLastCheckinPayloadShouldContain(string key)
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.TryGetProperty("last_checkin_payload", out var payload).Should().BeTrue();
        payload.TryGetProperty(key, out _).Should().BeTrue();
    }

    [Then(@"the heartbeat state is_alerting should be (true|false)")]
    public void ThenTheHeartbeatStateIsAlertingShouldBe(bool expected)
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.GetProperty("is_alerting").GetBoolean().Should().Be(expected);
    }

    [Then(@"the response should include a ""token"" string")]
    public void ThenResponseShouldIncludeTokenString()
    {
        ctx.HeartbeatState.Should().NotBeNull();
        ctx.HeartbeatState!.Value.TryGetProperty("token", out var token).Should().BeTrue();
        token.GetString().Should().NotBeNullOrEmpty();
    }

    [Then(@"the new token should have a ""([^""]*)"" prefix")]
    public void ThenTheNewTokenShouldHavePrefix(string prefix)
    {
        ctx.RotatedToken.Should().NotBeNull();
        ctx.RotatedToken!.Should().StartWith(prefix);
    }
}
