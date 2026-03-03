namespace GatosPagosBlazor.Models.Entities;

using GatosPagosBlazor.Models.ValueObjects;

public record StoreItem(
    string Name,
    string Description,
    int InStock,
    decimal Price,
    decimal? Discount = null,
    int? LimitPerCustomer = null
)
{
   public EntityId<StoreItem> Id { get; init; } = new EntityId<StoreItem>();

   public string Name { get; init; } = !string.IsNullOrWhiteSpace(Name)
       ? Name
       : throw new ArgumentException("Nome deve ser informado.", nameof(Name));

   public string Description { get; init; } = !string.IsNullOrWhiteSpace(Description)
       ? Description
       : throw new ArgumentException("Descrição deve ser informada.", nameof(Description));

   public int InStock { get; init; } = InStock >= 0
       ? InStock
       : throw new ArgumentOutOfRangeException(nameof(InStock), "Quantidade em estoque não pode ser negativa.");

   public decimal Price { get; init; } = ( Price > 0)
       ? Price
       : throw new ArgumentOutOfRangeException(nameof(Price), "Preço deve ser positivo e maior que zero.");

   public decimal? Discount { get; init; } = (Discount.HasValue && (Discount <= 0 || Discount >= Price))
       ? throw new ArgumentOutOfRangeException(nameof(Discount), "Desconto deve ser maior que zero e menor que o preço.")
       : Discount;

   public int? LimitPerCustomer { get; init; } = (LimitPerCustomer.HasValue && LimitPerCustomer <= 0)
       ? throw new ArgumentOutOfRangeException(nameof(LimitPerCustomer), "Limite por cliente deve ser maior que zero.")
       : LimitPerCustomer;
}