namespace SwitchPost.Pagination;

public sealed class ListParams
{
	public int? Limit { get; init; }
	public int? Offset { get; init; }
}

public sealed class CursorListParams
{
	public int? Limit { get; init; }
	public string? After { get; init; }
	public string? Before { get; init; }
}
