using SpecProject.Domain;

namespace SpecProject.Tests.Unit;

public sealed class ReleaseCallUpdateRulesTests
{
    [Fact]
    public void Update_ShouldSetModifiedDateAutomatically()
    {
        var entity = ReleaseCall.Create("Provider Update", 1, DateTime.UtcNow.AddHours(-1));

        entity.Update("Provider Updated", null);

        Assert.Equal("Provider Updated", entity.ProviderName);
        Assert.NotNull(entity.ModifiedDate);
    }
}
