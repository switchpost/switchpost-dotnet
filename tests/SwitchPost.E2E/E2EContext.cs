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
using SwitchPost;
using SwitchPost.Errors;
using SwitchPost.Models;
using SwitchPost.Pagination;

namespace SwitchPost.E2E;

public class E2EContext
{
    // Clients
    public SwitchPostClient Client { get; set; } = null!;
    public SwitchPostClient? AlternateClient { get; set; }

    // Current entities
    public Models.Task? Task { get; set; }
    public string? TaskId { get; set; }
    public Trigger? Trigger { get; set; }
    public string? TriggerId { get; set; }
    public TaskRun? Run { get; set; }
    public string? RunId { get; set; }
    public TaskRunAttempt? Attempt { get; set; }
    public string? AttemptId { get; set; }
    public Principal? Principal { get; set; }
    public string? PrincipalId { get; set; }
    public CreatePrincipalResponse? PrincipalResponse { get; set; }
    public PolicyBinding? Binding { get; set; }
    public string? BindingId { get; set; }
    public TenantSettings? Settings { get; set; }
    public TenantSettings? SavedSettings { get; set; }
    public SystemSettings? SystemSettings { get; set; }
    public SystemSettings? SavedSystemSettings { get; set; }
    public TaskResultMeta? ResultMeta { get; set; }

    // Secondary/alternate entities
    public Models.Task? SecondTask { get; set; }
    public string? SecondTaskId { get; set; }
    public Models.Task? RetryTask { get; set; }
    public string? RetryTaskId { get; set; }
    public Models.Task? ResultTask { get; set; }
    public string? ResultTaskId { get; set; }
    public Models.Task? BlobTask { get; set; }
    public string? BlobTaskId { get; set; }
    public Models.Task? FirstCreatedTask { get; set; }
    public string? FirstCreatedTaskId { get; set; }
    public string? ParentTaskId { get; set; }
    public string? PaginationTaskId { get; set; }
    public Principal? SecondPrincipal { get; set; }
    public string? SecondPrincipalId { get; set; }
    public TaskRun? RetriedRun { get; set; }
    public string? ReturnedApiKey { get; set; }

    // Pending create params (for multi-step task creation)
    public RetryPolicy? PendingRetryPolicy { get; set; }
    public RateLimit? PendingRateLimit { get; set; }
    public TaskExecutor? PendingExecutor { get; set; }
    public TaskExecutor? PendingUpdateExecutor { get; set; }

    // List responses
    public OffsetPage<Models.Task>? TaskList { get; set; }
    public IReadOnlyList<Trigger>? TriggerList { get; set; }
    public CursorPage<TaskRun>? RunList { get; set; }
    public CursorPage<TaskRunAttempt>? AttemptList { get; set; }
    public OffsetPage<Principal>? PrincipalList { get; set; }
    public IReadOnlyList<PolicyBinding>? BindingList { get; set; }
    public string? NextCursor { get; set; }

    // Heartbeat state
    public string[]? CheckinTokens { get; set; }
    public string? CurrentToken { get; set; }
    public string? RotatedToken { get; set; }
    public JsonElement? HeartbeatState { get; set; }

    // Result blob
    public Stream? BlobStream { get; set; }
    public Dictionary<string, string> BlobHeaders { get; } = new();
    public string? BlobETag { get; set; }
    public byte[]? BlobBody { get; set; }

    // Batch
    public BatchRunResponse? BatchResponse { get; set; }

    // Admin
    public CreateTenantResponse? TenantResponse { get; set; }

    // Error tracking
    public Exception? LastError { get; set; }
    public int LastStatusCode { get; set; } = 200;
    public Dictionary<string, object?> ErrorResponse { get; set; } = new();

    // Cleanup lists
    public List<string> CreatedTaskIds { get; } = [];
    public List<(string TaskId, string TriggerId)> CreatedTriggers { get; } = [];
    public List<string> CreatedPrincipalIds { get; } = [];
    public List<string> CreatedBindingIds { get; } = [];

    public void Initialize()
    {
        var baseUrl = Environment.GetEnvironmentVariable("SWITCHPOST_API_URL") ?? "http://localhost:8080";
        var apiKey = Environment.GetEnvironmentVariable("SWITCHPOST_API_KEY") ?? "";
        Client = new SwitchPostClient(new SwitchPostClientOptions
        {
            BaseUrl = baseUrl,
            ApiKey = apiKey,
        });
    }

    public async System.Threading.Tasks.Task CleanupAsync()
    {
        // Reverse dependency order: bindings → triggers → principals → tasks
        foreach (var bindingId in CreatedBindingIds)
        {
            try { await Client.Bindings.DeleteAsync(bindingId); } catch { }
        }

        foreach (var (taskId, triggerId) in CreatedTriggers)
        {
            try { await Client.Triggers.DeleteAsync(taskId, triggerId); } catch { }
        }

        foreach (var principalId in CreatedPrincipalIds)
        {
            try { await Client.Principals.DeleteAsync(principalId); } catch { }
        }

        foreach (var taskId in CreatedTaskIds)
        {
            try { await Client.Tasks.DeleteAsync(taskId); } catch { }
        }

        BlobStream?.Dispose();
        AlternateClient?.Dispose();
    }
}
