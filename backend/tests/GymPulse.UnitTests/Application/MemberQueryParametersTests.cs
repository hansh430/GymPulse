
using System.ComponentModel.DataAnnotations;
using GymPulse.Application.DTOs;
using Xunit;

namespace GymPulse.UnitTests.Application;

public class MemberQueryParametersTests
{
    private static bool IsValid(
        MemberQueryParameters parameters)
    {
        var context = new ValidationContext(parameters);

        var results = new List<ValidationResult>();

        return Validator.TryValidateObject(
            parameters,
            context,
            results,
            validateAllProperties: true);
    }

    [Fact]
    public void DefaultParameters_ShouldBeValid()
    {
        var parameters = new MemberQueryParameters();

        Assert.True(IsValid(parameters));
        Assert.Equal(1, parameters.PageNumber);
        Assert.Equal(10, parameters.PageSize);
        Assert.Equal("createdAt", parameters.SortBy);
        Assert.True(parameters.SortDescending);
        Assert.Null(parameters.IsActive);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public void InvalidPageSize_ShouldFailValidation(
        int pageSize)
    {
        var parameters = new MemberQueryParameters
        {
            PageSize = pageSize
        };

        Assert.False(IsValid(parameters));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(100)]
    public void ValidPageSize_ShouldPassValidation(
        int pageSize)
    {
        var parameters = new MemberQueryParameters
        {
            PageSize = pageSize
        };

        Assert.True(IsValid(parameters));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1000001)]
    public void InvalidPageNumber_ShouldFailValidation(
        int pageNumber)
    {
        var parameters = new MemberQueryParameters
        {
            PageNumber = pageNumber
        };

        Assert.False(IsValid(parameters));
    }

    [Theory]
    [InlineData("firstName")]
    [InlineData("lastName")]
    [InlineData("email")]
    [InlineData("createdAt")]
    public void ValidSortField_ShouldPassValidation(
        string sortBy)
    {
        var parameters = new MemberQueryParameters
        {
            SortBy = sortBy
        };

        Assert.True(IsValid(parameters));
    }

    [Theory]
    [InlineData("invalidField")]
    [InlineData("password")]
    public void InvalidSortField_ShouldFailValidation(
        string sortBy)
    {
        var parameters = new MemberQueryParameters
        {
            SortBy = sortBy
        };

        Assert.False(IsValid(parameters));
    }

    [Fact]
    public void SearchExceedingMaxLength_ShouldFailValidation()
    {
        var parameters = new MemberQueryParameters
        {
            Search = new string('a', 101)
        };

        Assert.False(IsValid(parameters));
    }
}
