

using GatosPagosBlazor.Models.Entities;
using GatosPagosBlazor.Models.Enums;

namespace GatosPagosBlazor.Models.Aggregates;

public record Purchase()
{
   public required Guid Id { get; init; } // Id de transação.
   public required User User { get; init; }
   public required IReadOnlyList<CartItem> CartItems { get; init; }
   public required PurchaseStatus Status { get; init; }

   /// <summary>
   /// Gets the total amount of the purchase by summing all cart item prices.
   /// This value is calculated every time the property is accessed.
   /// </summary>
   public decimal TotalAmount => CartItems.Sum(item => item.Price);

   
   // Timestamps para cada status relevante
   public required DateTime CreatedAt { get; init; }
   public DateTime? CanceledAt { get; init; }
   public DateTime? InvalidatedAt { get; init; }
   public DateTime? RefundedAt { get; init; }
   public DateTime? ValidatedAt { get; init; }
}
