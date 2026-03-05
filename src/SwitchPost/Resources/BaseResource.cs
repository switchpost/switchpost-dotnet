using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using SwitchPost.Internal;
using SwitchPost.Pagination;

namespace SwitchPost.Resources;

public abstract class BaseResource
{
	private readonly HttpClient _httpClient;
	private readonly SwitchPostClientOptions _options;

	protected BaseResource(HttpClient httpClient, SwitchPostClientOptions options)
	{
		_httpClient = httpClient;
		_options = options;
	}

	protected string BaseUrl => _options.BaseUrl!;

	protected async Task<T> RequestAsync<T>(HttpMethod method, string path, object? body = null, Dictionary<string, string>? query = null, CancellationToken ct = default)
	{
		using var request = BuildRequest(method, path, body, query);
		var response = await _httpClient.SendAsync(request, ct);
		await HttpRequestHelpers.ThrowOnError(response, ct);
		var result = await response.Content.ReadFromJsonAsync<T>(JsonConfig.Default, ct);
		return result!;
	}

	protected async System.Threading.Tasks.Task RequestVoidAsync(HttpMethod method, string path, object? body = null, CancellationToken ct = default)
	{
		using var request = BuildRequest(method, path, body, null);
		var response = await _httpClient.SendAsync(request, ct);
		await HttpRequestHelpers.ThrowOnError(response, ct);
	}

	protected async Task<Stream> RequestStreamAsync(HttpMethod method, string path, CancellationToken ct = default)
	{
		using var request = BuildRequest(method, path, null, null);
		var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
		await HttpRequestHelpers.ThrowOnError(response, ct);
		return await response.Content.ReadAsStreamAsync(ct);
	}

	protected async Task<OffsetPage<T>> OffsetListAsync<T>(string path, ListParams? parameters, CancellationToken ct = default)
	{
		var query = new Dictionary<string, string>();
		if (parameters?.Limit is not null) query["limit"] = parameters.Limit.Value.ToString();
		if (parameters?.Offset is not null) query["offset"] = parameters.Offset.Value.ToString();
		return await RequestAsync<OffsetPage<T>>(HttpMethod.Get, path, query: query, ct: ct);
	}

	protected async Task<CursorPage<T>> CursorListAsync<T>(string path, CursorListParams? parameters, Dictionary<string, string>? extraQuery = null, CancellationToken ct = default)
	{
		var query = new Dictionary<string, string>();
		if (parameters?.Limit is not null) query["limit"] = parameters.Limit.Value.ToString();
		if (parameters?.After is not null) query["after"] = parameters.After;
		if (parameters?.Before is not null) query["before"] = parameters.Before;
		if (extraQuery is not null) foreach (var kv in extraQuery) query[kv.Key] = kv.Value;
		return await RequestAsync<CursorPage<T>>(HttpMethod.Get, path, query: query, ct: ct);
	}

	protected async IAsyncEnumerable<T> OffsetAutoPagingAsync<T>(string path, ListParams? parameters, [EnumeratorCancellation] CancellationToken ct = default)
	{
		var offset = parameters?.Offset ?? 0;
		var limit = parameters?.Limit ?? 50;
		while (true)
		{
			var page = await OffsetListAsync<T>(path, new ListParams { Offset = offset, Limit = limit }, ct);
			foreach (var item in page.Items) yield return item;
			if (page.Items.Count < limit || offset + page.Items.Count >= page.Total) break;
			offset += page.Items.Count;
		}
	}

	protected async IAsyncEnumerable<T> CursorAutoPagingAsync<T>(string path, CursorListParams? parameters, Dictionary<string, string>? extraQuery = null, [EnumeratorCancellation] CancellationToken ct = default)
	{
		string? cursor = parameters?.After;
		var limit = parameters?.Limit;
		while (true)
		{
			var p = new CursorListParams { Limit = limit, After = cursor, Before = parameters?.Before };
			var page = await CursorListAsync<T>(path, p, extraQuery, ct);
			foreach (var item in page.Items) yield return item;
			if (!page.HasMore || page.NextCursor is null) break;
			cursor = page.NextCursor;
		}
	}

	protected async Task<IReadOnlyList<T>> SimpleListAsync<T>(string path, CancellationToken ct = default)
	{
		var result = await RequestAsync<ItemsWrapper<T>>(HttpMethod.Get, path, ct: ct);
		return result.Items ?? [];
	}

	private HttpRequestMessage BuildRequest(HttpMethod method, string path, object? body, Dictionary<string, string>? query)
	{
		var uriBuilder = new UriBuilder($"{BaseUrl}{path}");
		if (query is { Count: > 0 })
		{
			var qs = string.Join("&", query.Where(kv => kv.Value is not null)
				.Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value)}"));
			uriBuilder.Query = qs;
		}
		var request = new HttpRequestMessage(method, uriBuilder.Uri);
		if (body is not null)
		{
			var json = JsonSerializer.Serialize(body, JsonConfig.Default);
			request.Content = new StringContent(json, Encoding.UTF8, "application/json");
		}
		return request;
	}

	private sealed record ItemsWrapper<T>(IReadOnlyList<T>? Items);
}
