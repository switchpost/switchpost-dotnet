namespace SwitchPost.Pagination;

public sealed record CursorPage<T>(IReadOnlyList<T> Items, bool HasMore, string? NextCursor, string? PrevCursor);
