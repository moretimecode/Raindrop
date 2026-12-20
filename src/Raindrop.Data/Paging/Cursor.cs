namespace Raindrop.Data.Paging;

/// <summary>
/// 分页边界。未提供游标与显式提供零值或空字符串是不同的状态。
/// </summary>
public readonly record struct Cursor<T> where T : notnull
{
    private readonly T _value;

    public Cursor(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _value = value;
        HasValue = true;
    }

    /// <summary>没有分页边界，等同于默认实例。</summary>
    public static Cursor<T> Empty => default;

    public bool HasValue { get; }

    /// <summary>读取前应先检查是否有值。</summary>
    /// <exception cref="InvalidOperationException">当前游标为空。</exception>
    public T Value => HasValue ? _value : throw new InvalidOperationException("当前游标为空。");

    // 避免记录类型的默认格式化读取空游标的 Value，也不输出令牌内容。
    public override string ToString() => $"Cursor {{ HasValue = {HasValue} }}";
}
