namespace SwitchPost.Pagination;

public sealed record OffsetPage<T>(IReadOnlyList<T> Items, int Offset, int Limit, int Total);
