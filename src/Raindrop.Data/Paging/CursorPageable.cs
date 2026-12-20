namespace Raindrop.Data.Paging;

/// <summary>游标分页请求。排序和边界判断由查询实现负责。</summary>
public sealed class CursorPageable<TCursor> where TCursor : notnull
{
    public CursorPageable(int pageSize = 20)
        : this(Cursor<TCursor>.Empty, pageSize)
    {
    }

    public CursorPageable(Cursor<TCursor> cursor, int pageSize = 20)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
        Cursor = cursor;
        PageSize = pageSize;
    }

    /// <summary>首次查询为空，后续查询传入上页的下一页游标。</summary>
    public Cursor<TCursor> Cursor { get; }

    /// <summary>本次请求的分页单位数。</summary>
    public int PageSize { get; }
}
