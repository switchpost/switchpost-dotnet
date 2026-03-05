using System.Net;
using System.Text;
using System.Text.Json;

namespace SwitchPost.Tests.Helpers;

public sealed class MockHttpHandler : HttpMessageHandler
{
	private readonly Queue<(HttpStatusCode Status, string? Body)> _responses = new();
	private readonly List<(HttpMethod Method, Uri? Uri, string? Body)> _calls = new();

	public IReadOnlyList<(HttpMethod Method, Uri? Uri, string? Body)> Calls => _calls;

	public MockHttpHandler Respond(HttpStatusCode status, object? body = null)
	{
		var json = body is not null ? JsonSerializer.Serialize(body, SwitchPost.Internal.JsonConfig.Default) : null;
		_responses.Enqueue((status, json));
		return this;
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
	{
		string? requestBody = null;
		if (request.Content is not null)
			requestBody = await request.Content.ReadAsStringAsync(ct);
		_calls.Add((request.Method, request.RequestUri, requestBody));

		var (status, body) = _responses.Count > 0 ? _responses.Dequeue() : (HttpStatusCode.OK, null);
		var response = new HttpResponseMessage(status);
		if (body is not null)
			response.Content = new StringContent(body, Encoding.UTF8, "application/json");
		return response;
	}
}
