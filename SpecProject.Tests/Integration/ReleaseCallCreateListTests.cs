using System.Net;
using System.Net.Http.Json;
using SpecProject.Application.DTOs;

namespace SpecProject.Tests.Integration;

public sealed class ReleaseCallCreateListTests(ReleaseCallApiFactory factory) : IClassFixture<ReleaseCallApiFactory>
{
    [Fact]
    public async Task Create_Then_List_ShouldReturnCreatedItemWithAutoFields()
    {
        using var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync("/api/releasecalls", new CreateReleaseCallRequestDto("Provider List", 7));

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<ReleaseCallResponseDto>();
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created!.Id);
        Assert.True(created.CreateDate > DateTime.UtcNow.AddMinutes(-1));

        var listResponse = await client.GetAsync("/api/releasecalls");

        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        var items = await listResponse.Content.ReadFromJsonAsync<List<ReleaseCallResponseDto>>();
        Assert.NotNull(items);
        Assert.Contains(items!, x => x.Id == created.Id);
    }
}
