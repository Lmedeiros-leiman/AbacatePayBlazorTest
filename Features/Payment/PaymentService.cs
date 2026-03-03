using GatosPagosBlazor.Models.Entities;
using GatosPagosBlazor.Models.ValueObjects;
using GatosPagosBlazor.Models.Aggregates;
using GatosPagosBlazor.Models.Enums;
using AbacatePayMapping;
using AbacatePayMapping.Features.Payments.PixQrCode;

namespace GatosPagos.Features.Payment;

public class PaymentService
{
    private readonly AbacatePayClient _abacatePayClient;
    private readonly TransactionHistoryService _transactionHistory;

    public PaymentService(
        AbacatePayClient abacatePayClient,
        TransactionHistoryService transactionHistory)
    {
        _abacatePayClient = abacatePayClient;
        _transactionHistory = transactionHistory;
    }

    public PaymentSummary BuildSummary(IReadOnlyList<CartItem> items)
    {
        var quantity = items.Sum(item => item.Quantity);
        var total = items.Sum(item => item.TotalPrice);
        return new PaymentSummary(quantity, total);
    }

    public async Task<Result<PaymentQrCodeResult>> GeneratePixQrCodeAsync(
        IReadOnlyList<CartItem> items,
        User user,
        CancellationToken cancellationToken = default)
    {
        if (items.Count == 0)
        {
            return new Result<PaymentQrCodeResult>.Failure(
                new Error("CartEmpty", "Não é possível gerar QR Code com carrinho vazio."));
        }

        try
        {
            var summary = BuildSummary(items);
            var description = $"Compra de {summary.ItemQuantity} item(ns) - GatosPagos";

            var request = new GeneratePixQrCodeRequest
            {
                Amount = summary.TotalAmount,
                Description = description,
                ExpiresIn = 3600, // 1 hour
                Customer = new PixQrCodeCustomerRequest
                {
                    Name = user.Name,
                    Email = user.Email,
                    Cellphone = string.Empty,
                    TaxId = string.Empty
                },
                Metadata = new Dictionary<string, object?>
                {
                    ["userId"] = user.Id.Value.ToString(),
                    ["itemCount"] = items.Count,
                    ["totalQuantity"] = summary.ItemQuantity
                }
            };

            var pixQrCode = await _abacatePayClient.Payments.PixQrCode.Generate.ExecuteAsync(
                request,
                cancellationToken);

            var purchaseId = Guid.TryParse(pixQrCode.Id, out var parsedPurchaseId)
                ? parsedPurchaseId
                : Guid.NewGuid();

            // Create purchase record
            var purchase = new Purchase
            {
                Id = purchaseId,
                User = user,
                CartItems = items,
                Status = PurchaseStatus.PENDING,
                CreatedAt = DateTime.UtcNow
            };

            var addResult = _transactionHistory.AddPurchase(purchase);
            if (addResult is Result<Purchase>.Failure failure)
            {
                return new Result<PaymentQrCodeResult>.Failure(failure.Error);
            }

            return new Result<PaymentQrCodeResult>.Success(new PaymentQrCodeResult(
                pixQrCode.Id,
                pixQrCode.BrCode ?? string.Empty,
                pixQrCode.BrCodeBase64 ?? string.Empty,
                pixQrCode.Amount,
                pixQrCode.ExpiresAt));
        }
        catch (Exception ex)
        {
            return new Result<PaymentQrCodeResult>.Failure(
                new Error("QR_CODE_GENERATION_FAILED", $"Falha ao gerar QR Code: {ex.Message}"));
        }
    }

    public async Task<Result<PixQrCodeStatusData>> CheckPaymentStatusAsync(
        string pixQrCodeId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var status = await _abacatePayClient.Payments.PixQrCode.Check.ExecuteAsync(
                pixQrCodeId,
                cancellationToken);

            // Update purchase status if paid
            if (status.Status.Equals("PAID", StringComparison.OrdinalIgnoreCase))
            {
                if (Guid.TryParse(pixQrCodeId, out var purchaseId))
                {
                    _transactionHistory.UpdatePurchaseStatus(purchaseId, PurchaseStatus.VALID);
                }
            }

            return new Result<PixQrCodeStatusData>.Success(status);
        }
        catch (Exception ex)
        {
            return new Result<PixQrCodeStatusData>.Failure(
                new Error("STATUS_CHECK_FAILED", $"Falha ao verificar status: {ex.Message}"));
        }
    }

    public Result<string> ProcessPayment(IReadOnlyList<CartItem> items)
    {
        if (items.Count == 0)
        {
            return new Result<string>.Failure(new Error("CartEmpty", "Não é possível processar pagamento com carrinho vazio."));
        }

        var paymentId = $"PAY-{Guid.NewGuid():N}";
        return new Result<string>.Success(paymentId);
    }

    public IReadOnlyList<Purchase> GetTransactionHistory(Guid userId)
    {
        return _transactionHistory.GetPurchasesByUser(userId);
    }

    public IReadOnlyList<Purchase> GetTransactionsByStatus(PurchaseStatus status)
    {
        return _transactionHistory.GetPurchasesByStatus(status);
    }
}

public readonly record struct PaymentSummary(int ItemQuantity, decimal TotalAmount);

public readonly record struct PaymentQrCodeResult(
    string Id,
    string BrCode,
    string BrCodeBase64,
    decimal Amount,
    DateTimeOffset? ExpiresAt);
