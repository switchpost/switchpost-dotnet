using System.Text.Json;
using System.Text.Json.Serialization;

namespace SwitchPost.Internal;

internal static class JsonConfig
{
	public static JsonSerializerOptions Default { get; } = new()
	{
		PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
		PropertyNameCaseInsensitive = true,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
	};
}
