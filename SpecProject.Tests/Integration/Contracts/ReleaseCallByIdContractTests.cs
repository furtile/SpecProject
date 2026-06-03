using System.Net;
using System.Net.Http.Json;
using SpecProject.Application.DTOs;

namespace SpecProject.Tests.Integration.Contracts;

public sealed class ReleaseCallByIdContractTests(ReleaseCallApiFactory factory) : IClassFixture<ReleaseCallApiFactory>
{
    [Fact]
    public async Task GetById_And_PutById_ShouldReturnExpectedStatusCodesAndPayload()
    {
        using var client = factory.CreateClient();

        var createdResponse = await client.PostAsJsonAsync("/api/releasecalls", new CreateReleaseCallRequestDto("Provider ById", 5));
        var created = await createdResponse.Content.ReadFromJsonAsync<ReleaseCallResponseDto>();

        var getResponse = await client.GetAsync($"/api/releasecalls/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var updateResponse = await client.PutAsJsonAsync(
            $"/api/releasecalls/{created.Id}",
            new UpdateReleaseCallRequestDto("Provider Updated", 6));

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updated = await updateResponse.Content.ReadFromJsonAsync<ReleaseCallResponseDto>();
        Assert.NotNull(updated);
        Assert.Equal("Provider Updated", updated!.ProviderName);
        Assert.Equal(6, updated.LifeQty);
        Assert.NotNull(updated.ModifiedDate);
    }
}
