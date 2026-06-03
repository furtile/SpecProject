using System.Net;
using System.Net.Http.Json;
using SpecProject.Application.DTOs;

namespace SpecProject.Tests.Integration.Contracts;

public sealed class ReleaseCallDeleteContractTests(ReleaseCallApiFactory factory) : IClassFixture<ReleaseCallApiFactory>
{
    [Fact]
    public async Task DeleteById_ShouldReturnNoContent_AndNotFoundWhenMissing()
    {
        using var client = factory.CreateClient();

        var createdResponse = await client.PostAsJsonAsync("/api/releasecalls", new CreateReleaseCallRequestDto("Provider Delete", 2));
        var created = await createdResponse.Content.ReadFromJsonAsync<ReleaseCallResponseDto>();

        var deleteResponse = await client.DeleteAsync($"/api/releasecalls/{created!.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var missingResponse = await client.DeleteAsync($"/api/releasecalls/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }
}
