using System.Text.Json;

namespace TrainingApp.Tests;

/// <summary>
/// "Documentation as a test": every endpoint written in docs/openapi.json must exist in the
/// real application and answer with one of the status codes the document promises.
/// If someone changes an endpoint and forgets the documentation, this test fails.
/// </summary>
public class OpenApiContractTests : IClassFixture<AppFactory>
{
    private readonly AppFactory _factory;

    public OpenApiContractTests(AppFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task EveryDocumentedEndpoint_AnswersAsDocumented()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "docs", "openapi.json");
        Assert.True(File.Exists(path), "docs/openapi.json was not copied to the test output folder.");

        using var document = JsonDocument.Parse(await File.ReadAllTextAsync(path));
        var paths = document.RootElement.GetProperty("paths");
        var client = _factory.CreateBrowserLikeClient();
        int checkedEndpoints = 0;

        foreach (var endpoint in paths.EnumerateObject())
        {
            var documentedCodes = endpoint.Value.GetProperty("get").GetProperty("responses")
                .EnumerateObject().Select(r => r.Name).ToList();

            var response = await client.GetAsync(endpoint.Name);

            Assert.Contains(((int)response.StatusCode).ToString(), documentedCodes);
            checkedEndpoints++;
        }

        Assert.True(checkedEndpoints >= 3, "Expected at least /health/live, /health/ready and /metrics.");
    }
}
