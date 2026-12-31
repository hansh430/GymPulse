
using GymPulse.API.ExceptionHandling;
using GymPulse.Application.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Xunit;

namespace GymPulse.UnitTests.API;

public class GlobalExceptionHandlerTests
{
    private readonly GlobalExceptionHandler _handler =
        new(NullLogger<GlobalExceptionHandler>.Instance);

    [Theory]
    [InlineData("DuplicateMember", 409)]
    [InlineData("MemberNotFound", 404)]
    [InlineData("Validation", 400)]
    [InlineData("Argument", 400)]
    public async Task TryHandleAsync_KnownException_ShouldReturnExpectedStatus(
        string exceptionType,
        int expectedStatusCode)
    {
        // Arrange
        Exception exception = exceptionType switch
        {
            "DuplicateMember" =>
                new DuplicateMemberException(),

            "MemberNotFound" =>
                new MemberNotFoundException(Guid.NewGuid()),

            "Validation" =>
                new ValidationException("Invalid page size."),

            "Argument" =>
                new ArgumentException("Invalid member details."),

            _ => throw new InvalidOperationException()
        };

        var context = CreateHttpContext();

        // Act
        var handled = await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        using var response = await ReadResponseAsync(context);
        var body = response.RootElement;

        // Assert
        Assert.True(handled);

        Assert.Equal(
            expectedStatusCode,
            context.Response.StatusCode);

        Assert.Equal(
            expectedStatusCode,
            body.GetProperty("status").GetInt32());

        Assert.Equal(
            exception.Message,
            body.GetProperty("detail").GetString());

        Assert.Equal(
            "/api/members",
            body.GetProperty("instance").GetString());

        Assert.False(string.IsNullOrWhiteSpace(
            body.GetProperty("traceId").GetString()));

        Assert.StartsWith(
            "application/problem+json",
            context.Response.ContentType!);
    }

    [Fact]
    public async Task TryHandleAsync_UnexpectedException_ShouldHideInternalDetails()
    {
        // Arrange
        var exception = new InvalidOperationException(
            "Sensitive internal database information.");

        var context = CreateHttpContext();

        // Act
        var handled = await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        using var response = await ReadResponseAsync(context);
        var body = response.RootElement;

        // Assert
        Assert.True(handled);

        Assert.Equal(
            StatusCodes.Status500InternalServerError,
            context.Response.StatusCode);

        Assert.Equal(
            500,
            body.GetProperty("status").GetInt32());

        Assert.Equal(
            "An unexpected error occurred.",
            body.GetProperty("detail").GetString());

        Assert.DoesNotContain(
            exception.Message,
            body.GetRawText());
    }

    private static DefaultHttpContext CreateHttpContext()
    {
        var context = new DefaultHttpContext();

        context.Request.Path = "/api/members";
        context.TraceIdentifier = "gympulse-test-trace";

        context.Response.Body = new MemoryStream();

        return context;
    }

    private static async Task<JsonDocument> ReadResponseAsync(
        HttpContext context)
    {
        context.Response.Body.Position = 0;

        return await JsonDocument.ParseAsync(
            context.Response.Body);
    }
}
