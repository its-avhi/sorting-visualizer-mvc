using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SortingVisualizerMVC.Tests;

public class SortApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public SortApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
    }

    [Fact]
    public async Task ValidRequestReturnsStepsAndCompletion()
    {
        int[] values = [5, 2, 4, 1, 3];
        var response = await _client.PostAsJsonAsync("/api/sort", new { algorithm = "BubbleSort", array = values });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/x-ndjson", response.Content.Headers.ContentType?.MediaType);
        var lines = (await response.Content.ReadAsStringAsync()).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.True(lines.Length > 1);

        foreach (var line in lines[..^1])
        {
            using var step = JsonDocument.Parse(line);
            var type = step.RootElement.GetProperty("type").GetString();
            var i = step.RootElement.GetProperty("i").GetInt32();
            var j = step.RootElement.GetProperty("j").GetInt32();
            Assert.Contains(type, new[] { "compare", "swap" });
            if (type == "swap") (values[i], values[j]) = (values[j], values[i]);
        }

        using var lastLine = JsonDocument.Parse(lines[^1]);
        Assert.True(lastLine.RootElement.GetProperty("complete").GetBoolean());
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, values);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(101)]
    public async Task ArrayOutsideAllowedRangeIsRejected(int length)
    {
        var response = await _client.PostAsJsonAsync("/api/sort", new { algorithm = "BubbleSort", array = new int[length] });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UnknownAlgorithmIsRejected()
    {
        var response = await _client.PostAsJsonAsync("/api/sort", new { algorithm = "Unknown", array = new int[5] });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
