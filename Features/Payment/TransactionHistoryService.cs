using GatosPagosBlazor.Models.Aggregates;
using GatosPagosBlazor.Models.Enums;
using GatosPagosBlazor.Models.ValueObjects;

namespace GatosPagos.Features.Payment;

public class TransactionHistoryService
{
    private readonly List<Purchase> _purchases = [];
    public IReadOnlyList<Purchase> Purchases => _purchases;

    public event Action? OnChange;

    private void NotifyStateChanged() => OnChange?.Invoke();

    public Result<Purchase> AddPurchase(Purchase purchase)
    {
        try
        {
            _purchases.Add(purchase);
            NotifyStateChanged();
            return new Result<Purchase>.Success(purchase);
        }
        catch (Exception ex)
        {
            return new Result<Purchase>.Failure(new Error("PURCHASE_ADD_FAILED", ex.Message));
        }
    }

    public Result<Purchase> UpdatePurchaseStatus(Guid purchaseId, PurchaseStatus newStatus)
    {
        var purchase = _purchases.FirstOrDefault(p => p.Id == purchaseId);
        if (purchase == null)
        {
            return new Result<Purchase>.Failure(new Error("PurchaseNotFound", "Compra não encontrada."));
        }

        try
        {
            var now = DateTime.UtcNow;
            var updated = newStatus switch
            {
                PurchaseStatus.VALID => purchase with { Status = newStatus, ValidatedAt = now },
                PurchaseStatus.CANCELED => purchase with { Status = newStatus, CanceledAt = now },
                PurchaseStatus.INVALID => purchase with { Status = newStatus, InvalidatedAt = now },
                PurchaseStatus.REFUNDED => purchase with { Status = newStatus, RefundedAt = now },
                _ => purchase with { Status = newStatus }
            };

            var index = _purchases.IndexOf(purchase);
            _purchases[index] = updated;
            NotifyStateChanged();

            return new Result<Purchase>.Success(updated);
        }
        catch (Exception ex)
        {
            return new Result<Purchase>.Failure(new Error("PURCHASE_UPDATE_FAILED", ex.Message));
        }
    }

    public IReadOnlyList<Purchase> GetPurchasesByUser(Guid userId)
    {
        return _purchases.Where(p => p.User.Id.Value == userId).ToList();
    }

    public Purchase? GetPurchaseById(Guid purchaseId)
    {
        return _purchases.FirstOrDefault(p => p.Id == purchaseId);
    }

    public IReadOnlyList<Purchase> GetPurchasesByStatus(PurchaseStatus status)
    {
        return _purchases.Where(p => p.Status == status).ToList();
    }
}
