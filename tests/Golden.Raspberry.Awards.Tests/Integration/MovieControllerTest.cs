using FluentAssertions;
using Golden.Raspberry.Awards.WebAPI.Commands;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Text.Json;
using Xunit;

namespace Golden.Raspberry.Awards.Tests.Integration;

public partial class MovieControllerTest
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public MovieControllerTest(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact(DisplayName = "GET Award Range should return valid response")]
    public async Task GetAwardRangeShouldReturnValidResponse()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/movies/award-range");

        // Assert
        response.EnsureSuccessStatusCode();
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        var contents = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<AwardRangeResponse>(contents, options);

        result.Should().NotBeNull();
        result!.Min.Should().NotBeNull();
        result!.Max.Should().NotBeNull();
    }

    [Fact(DisplayName = "GET Award Range should return producers with valid intervals")]
    public async Task GetAwardRangeShouldReturnProducersWithValidIntervals()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/movies/award-range");

        // Assert
        response.EnsureSuccessStatusCode();
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        var contents = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<AwardRangeResponse>(contents, options);

        result.Should().NotBeNull();

        foreach (var item in result!.Min!)
        {
            item.Producer.Should().NotBeNullOrWhiteSpace();
            item.Interval.Should().Be(item.FollowingWin - item.PreviousWin);
            item.Interval.Should().BeGreaterThan(0);
            item.PreviousWin.Should().BeLessThan(item.FollowingWin);
            item.PreviousWin.Should().BeGreaterThan(0);
            item.FollowingWin.Should().BeGreaterThan(0);
        }

        foreach (var item in result.Max!)
        {
            item.Producer.Should().NotBeNullOrWhiteSpace();
            item.Interval.Should().Be(item.FollowingWin - item.PreviousWin);
            item.Interval.Should().BeGreaterThan(0);
            item.PreviousWin.Should().BeLessThan(item.FollowingWin);
            item.PreviousWin.Should().BeGreaterThan(0);
            item.FollowingWin.Should().BeGreaterThan(0);
        }
    }

    [Fact(DisplayName = "GET Award Range should return minimum interval correctly")]
    public async Task GetAwardRangeShouldReturnMinimumIntervalCorrectly()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/movies/award-range");

        // Assert
        response.EnsureSuccessStatusCode();
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        var contents = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<AwardRangeResponse>(contents, options);

        result.Should().NotBeNull();
        result!.Min.Should().NotBeNull();

        if (result.Min!.Any())
        {
            var minInterval = result.Min!.Min(x => x.Interval);
            result.Min.Should().OnlyContain(x => x.Interval == minInterval);

            if (result.Max!.Any())
            {
                var maxInterval = result.Max!.Max(x => x.Interval);
                minInterval.Should().BeLessThanOrEqualTo(maxInterval);
            }
        }
    }

    [Fact(DisplayName = "GET Award Range should return maximum interval correctly")]
    public async Task GetAwardRangeShouldReturnMaximumIntervalCorrectly()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/movies/award-range");

        // Assert
        response.EnsureSuccessStatusCode();
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        var contents = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<AwardRangeResponse>(contents, options);

        result.Should().NotBeNull();
        result!.Max.Should().NotBeNull();

        if (result.Max!.Any())
        {
            var maxInterval = result.Max!.Max(x => x.Interval);
            result.Max.Should().OnlyContain(x => x.Interval == maxInterval);

            if (result.Min!.Any())
            {
                var minInterval = result.Min!.Min(x => x.Interval);
                maxInterval.Should().BeGreaterThanOrEqualTo(minInterval);
            }
        }
    }
}