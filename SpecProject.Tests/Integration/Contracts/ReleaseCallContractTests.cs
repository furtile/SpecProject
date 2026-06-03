using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SpecProject.Application.DTOs;

namespace SpecProject.Tests.Integration.Contracts;

public sealed class ReleaseCallContractTests(ReleaseCallApiFactory factory) : IClassFixture<ReleaseCallApiFactory>
{
    [Fact]
    public async Task Post_And_GetCollection_ShouldFollowContractShape()
    {
        using var client = factory.CreateClient();
        var createRequest = new CreateReleaseCallRequestDto("Provider A", 10);

        var postResponse = await client.PostAsJsonAsync("/api/releasecalls", createRequest);

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var created = await postResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(created.TryGetProperty("id", out var idProperty));
        Assert.NotEqual(Guid.Empty, idProperty.GetGuid());
        Assert.True(created.TryGetProperty("createDate", out _));
        Assert.Equal("Provider A", created.GetProperty("providerName").GetString());
        Assert.Equal(10, created.GetProperty("lifeQty").GetInt32());

        var getResponse = await client.GetAsync("/api/releasecalls");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var body = await getResponse.Content.ReadAsStringAsync();
        Assert.Contains("providerName", body, StringComparison.OrdinalIgnoreCase);
    }
}
