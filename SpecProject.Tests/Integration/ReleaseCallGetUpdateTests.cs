using System.Net;
using System.Net.Http.Json;
using SpecProject.Application.DTOs;

namespace SpecProject.Tests.Integration;

public sealed class ReleaseCallGetUpdateTests(ReleaseCallApiFactory factory) : IClassFixture<ReleaseCallApiFactory>
{
    [Fact]
    public async Task GetById_Then_Update_ShouldSetModifiedDate()
    {
        using var client = factory.CreateClient();

        var createdResponse = await client.PostAsJsonAsync("/api/releasecalls", new CreateReleaseCallRequestDto("Provider Flow", 9));
        var created = await createdResponse.Content.ReadFromJsonAsync<ReleaseCallResponseDto>();

        var getResponse = await client.GetAsync($"/api/releasecalls/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var updateResponse = await client.PutAsJsonAsync(
            $"/api/releasecalls/{created.Id}",
            new UpdateReleaseCallRequestDto(null, 11));

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updated = await updateResponse.Content.ReadFromJsonAsync<ReleaseCallResponseDto>();

        Assert.NotNull(updated);
        Assert.Equal(11, updated!.LifeQty);
        Assert.NotNull(updated.ModifiedDate);
    }
}
