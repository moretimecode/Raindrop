namespace Raindrop.Data.Paging;

/// <summary>游标分页结果。最后一页省略下一页游标。</summary>
public sealed class CursorPageableResult<TItem, TCursor> where TCursor : notnull
{
    public CursorPageableResult(List<TItem> items, Cursor<TCursor> nextCursor = default)
    {
        ArgumentNullException.ThrowIfNull(items);
        Items = Array.AsReadOnly(items.ToArray());
        NextCursor = nextCursor;
    }

    /// <summary>本页数据的只读浅快照。</summary>
    public IReadOnlyList<TItem> Items { get; }

    /// <summary>继续查询的边界，由查询实现提供。</summary>
    public Cursor<TCursor> NextCursor { get; }

    public bool HasMore => NextCursor.HasValue;
}
