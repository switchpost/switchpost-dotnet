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
using Reqnroll;
using SwitchPost.Errors;

namespace SwitchPost.E2E;

public static class Helpers
{
    public static async System.Threading.Tasks.Task SafeCallAsync(E2EContext ctx, Func<System.Threading.Tasks.Task> action, int successStatus = 200)
    {
        try
        {
            await action();
            ctx.LastStatusCode = successStatus;
            ctx.LastError = null;
            ctx.ErrorResponse.Clear();
        }
        catch (ApiException ex)
        {
            ctx.LastError = ex;
            ctx.LastStatusCode = ex.StatusCode;
            ctx.ErrorResponse["status"] = ex.StatusCode;
            ctx.ErrorResponse["title"] = ex.Title;
            ctx.ErrorResponse["detail"] = ex.Message;
            ctx.ErrorResponse["type"] = ex.ErrorType;
            ctx.ErrorResponse["errors"] = ex.Errors;
        }
    }

    public static async System.Threading.Tasks.Task<T?> SafeCallAsync<T>(E2EContext ctx, Func<System.Threading.Tasks.Task<T>> action, int successStatus = 200) where T : class
    {
        try
        {
            var result = await action();
            ctx.LastStatusCode = successStatus;
            ctx.LastError = null;
            ctx.ErrorResponse.Clear();
            return result;
        }
        catch (ApiException ex)
        {
            ctx.LastError = ex;
            ctx.LastStatusCode = ex.StatusCode;
            ctx.ErrorResponse["status"] = ex.StatusCode;
            ctx.ErrorResponse["title"] = ex.Title;
            ctx.ErrorResponse["detail"] = ex.Message;
            ctx.ErrorResponse["type"] = ex.ErrorType;
            ctx.ErrorResponse["errors"] = ex.Errors;
            return null;
        }
    }

    public static Dictionary<string, string> ParseTable(DataTable table)
    {
        var result = new Dictionary<string, string>();
        foreach (var row in table.Rows)
        {
            if (row.Count >= 2)
                result[row[0]] = row[1];
        }
        return result;
    }

    public static object ParseValue(string raw)
    {
        if (raw.Equals("true", StringComparison.OrdinalIgnoreCase)) return true;
        if (raw.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;
        if (raw.Equals("null", StringComparison.OrdinalIgnoreCase)) return null!;
        if ((raw.StartsWith('{') || raw.StartsWith('[')) && raw.Length > 1)
        {
            try { return JsonDocument.Parse(raw).RootElement; }
            catch { }
        }
        if (int.TryParse(raw, out var intVal)) return intVal;
        if (double.TryParse(raw, out var dblVal) && raw.Contains('.')) return dblVal;
        return raw;
    }

    public static JsonElement? ParseJsonElement(string raw)
    {
        try { return JsonDocument.Parse(raw).RootElement; }
        catch { return null; }
    }

    public static async System.Threading.Tasks.Task<Models.TaskRun> WaitForTerminalStatus(SwitchPostClient client, string runId, int timeoutSeconds = 60)
    {
        var deadline = DateTime.UtcNow.AddSeconds(timeoutSeconds);
        while (DateTime.UtcNow < deadline)
        {
            var run = await client.Runs.GetAsync(runId);
            var status = run.Status.ToLowerInvariant();
            if (status is "completed" or "failed" or "cancelled")
                return run;
            await System.Threading.Tasks.Task.Delay(2000);
        }
        throw new TimeoutException($"Run {runId} did not reach terminal status within {timeoutSeconds}s");
    }

    public static string SubstitutePlaceholders(string value, E2EContext ctx)
    {
        return value
            .Replace("<task_id>", ctx.TaskId ?? "")
            .Replace("<source_task_id>", ctx.SecondTaskId ?? "")
            .Replace("<trigger_id>", ctx.TriggerId ?? "")
            .Replace("<run_id>", ctx.RunId ?? "")
            .Replace("<principal_id>", ctx.PrincipalId ?? "");
    }
}
