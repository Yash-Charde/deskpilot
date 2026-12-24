using Tickets.Api.Models;

namespace Tickets.UnitTests;

public class PagedResultTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(20, 1)]
    [InlineData(21, 2)]
    [InlineData(41, 3)]
    public void TotalPages_RoundsUp(int totalCount, int expectedPages)
    {
        var result = new PagedResult<string>([], Page: 1, PageSize: 20, totalCount);

        Assert.Equal(expectedPages, result.TotalPages);
    }
}