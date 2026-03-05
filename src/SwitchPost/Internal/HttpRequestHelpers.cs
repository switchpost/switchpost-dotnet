using System.Net.Http.Headers;
using System.Text.Json;
using SwitchPost.Errors;

namespace SwitchPost.Internal;

internal static class HttpRequestHelpers
{
	public static void ConfigureHeaders(HttpClient httpClient, SwitchPostClientOptions options)
	{
		httpClient.DefaultRequestHeaders.Add("SwitchPost-Version", options.Version);
		httpClient.DefaultRequestHeaders.Add("User-Agent", $"switchpost-dotnet/{SwitchPostVersion.SdkVersion}");
		httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

		if (options.ApiKey is not null)
			httpClient.DefaultRequestHeaders.Add("Authorization", $"ApiKey {options.ApiKey}");
		else if (options.AccessToken is not null)
			httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.AccessToken);

		httpClient.Timeout = options.Timeout;
	}

	public static async System.Threading.Tasks.Task ThrowOnError(HttpResponseMessage response, CancellationToken ct)
	{
		if (response.IsSuccessStatusCode) return;

		string body;
		try { body = await response.Content.ReadAsStringAsync(ct); }
		catch
		{
			throw new ApiException((int)response.StatusCode, "about:blank",
				response.ReasonPhrase ?? "Unknown Error", $"HTTP {(int)response.StatusCode}", null, null);
		}

		try
		{
			using var doc = JsonDocument.Parse(body);
			var root = doc.RootElement;

			var type = root.TryGetProperty("type", out var t) ? t.GetString() ?? "about:blank" : "about:blank";
			var title = root.TryGetProperty("title", out var ti) ? ti.GetString() ?? $"HTTP {(int)response.StatusCode}" : $"HTTP {(int)response.StatusCode}";
			var detail = root.TryGetProperty("detail", out var d) ? d.GetString() ?? $"HTTP {(int)response.StatusCode}" : $"HTTP {(int)response.StatusCode}";
			var instance = root.TryGetProperty("instance", out var i) ? i.GetString() : null;

			IReadOnlyList<ErrorDetail>? errors = null;
			if (root.TryGetProperty("errors", out var errorsEl) && errorsEl.ValueKind == JsonValueKind.Array)
			{
				var list = new List<ErrorDetail>();
				foreach (var e in errorsEl.EnumerateArray())
				{
					var loc = e.TryGetProperty("location", out var l) ? l.GetString() : null;
					var msg = e.TryGetProperty("message", out var m) ? m.GetString() ?? "" : "";
					var val = e.TryGetProperty("value", out var v) ? (object?)v.GetString() : null;
					list.Add(new ErrorDetail(loc, msg, val));
				}
				errors = list;
			}

			throw ApiException.Build((int)response.StatusCode, type, title, detail, instance, errors);
		}
		catch (ApiException) { throw; }
		catch
		{
			throw new ApiException((int)response.StatusCode, "about:blank",
				response.ReasonPhrase ?? "Unknown Error", body, null, null);
		}
	}
}
