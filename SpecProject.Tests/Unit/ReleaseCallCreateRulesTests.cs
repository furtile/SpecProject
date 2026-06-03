using SpecProject.Domain;

namespace SpecProject.Tests.Unit;

public sealed class ReleaseCallCreateRulesTests
{
    [Fact]
    public void Create_ShouldGenerateIdAndCreateDateAutomatically()
    {
        var before = DateTime.UtcNow;

        var entity = ReleaseCall.Create("Provider Unit", 3);

        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.True(entity.CreateDate >= before);
        Assert.Null(entity.ModifiedDate);
        Assert.Equal("Provider Unit", entity.ProviderName);
        Assert.Equal(3, entity.LifeQty);
    }
}
