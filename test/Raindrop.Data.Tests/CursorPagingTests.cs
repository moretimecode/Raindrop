using Raindrop.Data.Paging;

namespace Raindrop.Data.Tests;

public class CursorPagingTests
{
    [Fact]
    public void Empty_IsDefaultAndRejectsValueAccess()
    {
        var cursor = Cursor<long>.Empty;

        Assert.Equal(default(Cursor<long>), cursor);
        Assert.False(cursor.HasValue);
        Assert.Throws<InvalidOperationException>(() => cursor.Value);
        Assert.Throws<InvalidOperationException>(() => new Cursor<string>().Value);
        Assert.NotNull(cursor.ToString());
    }

    [Fact]
    public void Cursor_DistinguishesZeroFromEmpty()
    {
        var cursor = new Cursor<long>(0);

        Assert.True(cursor.HasValue);
        Assert.Equal(0L, cursor.Value);
        Assert.NotEqual(Cursor<long>.Empty, cursor);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc123")]
    public void Cursor_PreservesStringTokens(string token)
    {
        var cursor = new Cursor<string>(token);

        Assert.True(cursor.HasValue);
        Assert.Equal(token, cursor.Value);
    }

    [Fact]
    public void Cursor_RejectsNull()
    {
        Assert.Throws<ArgumentNullException>("value", () => new Cursor<string>(null!));
    }

    [Fact]
    public void FirstPage_DefaultsToTwentyWithoutCursor()
    {
        var page = new CursorPageable<string>();

        Assert.Equal(20, page.PageSize);
        Assert.False(page.Cursor.HasValue);
        Assert.Equal(5, new CursorPageable<long>(5).PageSize);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Page_RejectsNonPositiveSizeWithOrWithoutCursor(int size)
    {
        Assert.Throws<ArgumentOutOfRangeException>("pageSize", () => new CursorPageable<int>(size));
        Assert.Throws<ArgumentOutOfRangeException>("pageSize",
            () => new CursorPageable<int>(new Cursor<int>(42), size));
    }

    [Fact]
    public void NextPage_RoundTripsCompositeCursor()
    {
        var boundary = new Cursor<(long Timestamp, long Id)>((1000, 104));
        var result = new CursorPageableResult<string, (long Timestamp, long Id)>(["A", "B"], boundary);

        Assert.True(result.HasMore);
        var next = new CursorPageable<(long Timestamp, long Id)>(result.NextCursor, 2);
        Assert.Equal((1000L, 104L), next.Cursor.Value);
        Assert.Equal(2, next.PageSize);
    }

    [Fact]
    public void Result_UsesReadOnlySnapshotAndDoesNotInferMoreFromCount()
    {
        var items = new List<string> { "A", "B" };
        var result = new CursorPageableResult<string, long>(items);
        items.Clear();

        Assert.Equal(new[] { "A", "B" }, result.Items);
        Assert.False(result.HasMore);
        if (result.Items is IList<string> list)
            Assert.Throws<NotSupportedException>(() => list[0] = "C");
    }

    [Fact]
    public void EmptyResult_HasNoNextCursor()
    {
        var result = new CursorPageableResult<int, string>([]);

        Assert.Empty(result.Items);
        Assert.False(result.HasMore);
        Assert.False(result.NextCursor.HasValue);
    }

    [Fact]
    public void Result_RejectsNullItems()
    {
        Assert.Throws<ArgumentNullException>("items", () => new CursorPageableResult<int, long>(null!));
    }
}
