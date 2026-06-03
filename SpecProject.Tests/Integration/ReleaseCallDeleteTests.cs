using System.Net;
using System.Net.Http.Json;
using SpecProject.Application.DTOs;

namespace SpecProject.Tests.Integration;

public sealed class ReleaseCallDeleteTests(ReleaseCallApiFactory factory) : IClassFixture<ReleaseCallApiFactory>
{
    [Fact]
    public async Task Delete_Then_Get_ShouldReturnNotFound()
    {
        using var client = factory.CreateClient();

        var createdResponse = await client.PostAsJsonAsync("/api/releasecalls", new CreateReleaseCallRequestDto("Provider Remove", 12));
        var created = await createdResponse.Content.ReadFromJsonAsync<ReleaseCallResponseDto>();

        var deleteResponse = await client.DeleteAsync($"/api/releasecalls/{created!.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getAfterDelete = await client.GetAsync($"/api/releasecalls/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getAfterDelete.StatusCode);
    }
}
