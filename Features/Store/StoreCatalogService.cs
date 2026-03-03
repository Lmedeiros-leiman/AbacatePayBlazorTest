using GatosPagosBlazor.Models.Entities;
using GatosPagosBlazor.Models.ValueObjects;

namespace GatosPagos.Features.Store;

public sealed class StoreCatalogService
{
    private static readonly IReadOnlyList<StoreItem> Items =
    [
        new("Cat Food Premium", "Dry food 3kg for adult cats.", 50, 79.90m)
        {
            Id = new EntityId<StoreItem>(Guid.Parse("11111111-1111-1111-1111-111111111111"))
        },
        new("Cat Litter", "Unscented litter 12L.", 80, 34.90m)
        {
            Id = new EntityId<StoreItem>(Guid.Parse("22222222-2222-2222-2222-222222222222"))
        },
        new("Cat Toy Mouse", "Interactive plush mouse toy.", 100, 14.90m)
        {
            Id = new EntityId<StoreItem>(Guid.Parse("33333333-3333-3333-3333-333333333333"))
        },
        new("Scratcher Board", "Cardboard scratcher board.", 40, 39.90m)
        {
            Id = new EntityId<StoreItem>(Guid.Parse("44444444-4444-4444-4444-444444444444"))
        },
        new("Treats Mix", "Salmon flavor training treats.", 60, 19.90m)
        {
            Id = new EntityId<StoreItem>(Guid.Parse("55555555-5555-5555-5555-555555555555"))
        }
    ];

    public IReadOnlyList<StoreItem> GetAll() => Items;
}
