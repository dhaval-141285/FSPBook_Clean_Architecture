using FSPBook.Application.Common;

namespace FSPBook.Tests.Application;

public class PagedResultTests
{
    [Fact]
    public void ReportsPagesAndItemNumbers()
    {
        var secondPage = new PagedResult<int>([11, 12], Page: 2, PageSize: 10, TotalCount: 12);

        Assert.Equal(2, secondPage.TotalPages);
        Assert.True(secondPage.HasPrevious);
        Assert.False(secondPage.HasNext);
        Assert.Equal(11, secondPage.FirstItemNumber);
        Assert.Equal(12, secondPage.LastItemNumber);
    }

    [Fact]
    public void EmptyResultHasOnePageAndNoItemNumbers()
    {
        var empty = new PagedResult<int>([], Page: 1, PageSize: 10, TotalCount: 0);

        Assert.Equal(1, empty.TotalPages);
        Assert.False(empty.HasNext);
        Assert.Equal(0, empty.FirstItemNumber);
        Assert.Equal(0, empty.LastItemNumber);
    }
}
