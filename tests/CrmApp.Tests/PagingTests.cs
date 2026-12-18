using CrmApp;

namespace CrmApp.Tests;

public class PagingTests
{
    private static readonly IReadOnlyList<int> Numbers = Enumerable.Range(1, 11).ToList();

    [Fact]
    public void The_first_page_holds_ten_items()
    {
        var page = Paging.Page(Numbers, 0, 10);

        Assert.Equal(10, page.Items.Count);
        Assert.Equal(1, page.Items[0]);
        Assert.True(page.HasNext);
        Assert.False(page.HasPrevious);
    }

    [Fact]
    public void The_last_page_holds_the_rest()
    {
        var page = Paging.Page(Numbers, 1, 10);

        Assert.Equal(11, Assert.Single(page.Items));
        Assert.False(page.HasNext);
        Assert.True(page.HasPrevious);
    }

    [Fact]
    public void A_page_number_past_the_end_gives_the_last_page()
    {
        var page = Paging.Page(Numbers, 5, 10);

        Assert.Equal(1, page.PageIndex);
        Assert.Equal(11, Assert.Single(page.Items));
    }

    [Fact]
    public void An_empty_list_still_has_one_page()
    {
        var page = Paging.Page(Array.Empty<int>(), 0, 10);

        Assert.Empty(page.Items);
        Assert.Equal(1, page.TotalPages);
        Assert.False(page.HasNext);
    }

    [Fact]
    public void A_page_size_of_zero_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Paging.Page(Numbers, 0, 0));
    }
}
