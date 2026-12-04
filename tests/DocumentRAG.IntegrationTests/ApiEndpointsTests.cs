using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Xunit;

namespace DocumentRAG.IntegrationTests;

public sealed class ApiEndpointsTests : IClassFixture<IntegrationTestFactory>
{
    private readonly HttpClient _client;

    public ApiEndpointsTests(IntegrationTestFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetDocuments_ReturnsOkAndJsonArray()
    {
        var response = await _client.GetAsync("/api/documents");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task PostSearch_EmptyQuery_ReturnsBadRequest()
    {
        var payload = new { query = "   ", topK = 5 };

        var response = await _client.PostAsJsonAsync("/api/search", payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostSearch_ValidQuery_ReturnsOk()
    {
        var payload = new { query = "semantic vector search", topK = 5 };

        var response = await _client.PostAsJsonAsync("/api/search", payload);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PostDocument_MultipartUpload_Succeeds()
    {
        using var content = new MultipartFormDataContent();
        var fileBytes = Encoding.UTF8.GetBytes("Sample document text for RAG indexing.");
        using var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        content.Add(fileContent, "file", "sample-integration-test.txt");

        var response = await _client.PostAsync("/api/documents", content);

        Assert.True(
            response.StatusCode is HttpStatusCode.OK or HttpStatusCode.Created or HttpStatusCode.Accepted,
            $"Unexpected status code: {(int)response.StatusCode} ({response.StatusCode})");
    }
}
