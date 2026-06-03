namespace SpecProject.Domain;

public sealed class ReleaseCall
{
    public Guid Id { get; private set; }
    public DateTime CreateDate { get; private set; }
    public DateTime? ModifiedDate { get; private set; }
    public string ProviderName { get; private set; } = string.Empty;
    public int LifeQty { get; private set; }

    private ReleaseCall()
    {
    }

    public static ReleaseCall Create(string providerName, int lifeQty, DateTime? now = null)
    {
        ValidateProviderName(providerName);
        ValidateLifeQty(lifeQty);

        return new ReleaseCall
        {
            Id = Guid.NewGuid(),
            CreateDate = now ?? DateTime.UtcNow,
            ProviderName = providerName.Trim(),
            LifeQty = lifeQty,
            ModifiedDate = null
        };
    }

    public void Update(string? providerName, int? lifeQty, DateTime? now = null)
    {
        if (providerName is null && lifeQty is null)
        {
            throw new ArgumentException("At least one field must be informed for update.");
        }

        if (providerName is not null)
        {
            ValidateProviderName(providerName);
            ProviderName = providerName.Trim();
        }

        if (lifeQty is not null)
        {
            ValidateLifeQty(lifeQty.Value);
            LifeQty = lifeQty.Value;
        }

        ModifiedDate = now ?? DateTime.UtcNow;
    }

    private static void ValidateProviderName(string providerName)
    {
        if (string.IsNullOrWhiteSpace(providerName))
        {
            throw new ArgumentException("ProviderName is required.");
        }

        if (providerName.Trim().Length > 200)
        {
            throw new ArgumentException("ProviderName must have up to 200 characters.");
        }
    }

    private static void ValidateLifeQty(int lifeQty)
    {
        if (lifeQty < 0)
        {
            throw new ArgumentException("LifeQty must be greater than or equal to zero.");
        }
    }
}
