
using GymPulse.Application.Common;
using Xunit;

namespace GymPulse.UnitTests.Common;

public class PagedResponseTests
{
    [Theory]
    [InlineData(0, 10, 0)]
    [InlineData(10, 10, 1)]
    [InlineData(11, 10, 2)]
    [InlineData(53, 10, 6)]
    [InlineData(100, 20, 5)]
    [InlineData(101, 20, 6)]
    public void TotalPages_ShouldCalculateCorrectly(
        int totalCount,
        int pageSize,
        int expectedTotalPages)
    {
        // Arrange
        var response = new PagedResponse<int>(
            Array.Empty<int>(),
            totalCount,
            1,
            pageSize);

        // Assert
        Assert.Equal(
            expectedTotalPages,
            response.TotalPages);
    }

    [Theory]
    [InlineData(1, false, true)]
    [InlineData(2, true, true)]
    [InlineData(3, true, false)]
    public void NavigationProperties_ShouldReturnCorrectValues(
        int pageNumber,
        bool expectedPreviousPage,
        bool expectedNextPage)
    {
        // Arrange
        var response = new PagedResponse<int>(
            Array.Empty<int>(),
            totalCount: 25,
            pageNumber: pageNumber,
            pageSize: 10);

        // Assert
        Assert.Equal(
            expectedPreviousPage,
            response.HasPreviousPage);

        Assert.Equal(
            expectedNextPage,
            response.HasNextPage);
    }

    [Fact]
    public void Constructor_WithInvalidPageSize_ShouldThrowException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PagedResponse<int>(
                Array.Empty<int>(), 10, 1, 0));
    }

    [Fact]
    public void Constructor_WithInvalidPageNumber_ShouldThrowException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PagedResponse<int>(
                Array.Empty<int>(), 10, 0, 10));
    }

    [Fact]
    public void Constructor_WithNegativeTotalCount_ShouldThrowException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PagedResponse<int>(
                Array.Empty<int>(), -1, 1, 10));
    }
}
