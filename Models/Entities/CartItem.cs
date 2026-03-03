using GatosPagosBlazor.Models.ValueObjects;

namespace GatosPagosBlazor.Models.Entities;

public sealed partial record CartItem(
   StoreItem StoreItem,
   int Quantity
)
{
   public EntityId<CartItem> Id { get; init; } = new EntityId<CartItem>();
   public string Name { get; init; } = StoreItem.Name;
   public decimal Price { get; init; } = StoreItem.Discount.HasValue
      ? StoreItem.Price - StoreItem.Discount.Value
      : StoreItem.Price;
   public int Quantity { get; init; } = ValidateQuantity(Quantity, StoreItem.InStock, StoreItem.LimitPerCustomer);
   public decimal TotalPrice => Price * Quantity;
   public EntityId<StoreItem> StoreItemId { get; init; } = StoreItem.Id;

   private static int ValidateQuantity(int quantity, int inStock, int? limitPerCustomer)
   {
      if (quantity <= 0)
         throw new ArgumentOutOfRangeException(nameof(quantity), "A quantidade deve ser maior que zero.");
      if (quantity > inStock)
         throw new ArgumentOutOfRangeException(nameof(quantity), "A quantidade não pode ser maior que o estoque disponível.");
      if (limitPerCustomer.HasValue && quantity > limitPerCustomer.Value)
         throw new ArgumentOutOfRangeException(nameof(quantity), "A quantidade não pode exceder o limite por cliente.");
      return quantity;
   }
}