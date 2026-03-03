using GatosPagosBlazor.Models.Entities;
using GatosPagosBlazor.Models.ValueObjects;

namespace GatosPagos.Features.Cart;

public class CartService
{
    private readonly List<CartItem> _cartItems = [];
    private bool _paymentAccessGranted;
    public IReadOnlyList<CartItem> CartItems => _cartItems;
    public int ItemKindsCount => _cartItems.Count;
    public int ItemQuantityCount => _cartItems.Sum(item => item.Quantity);
    public bool CanAccessPayment => _paymentAccessGranted && _cartItems.Count > 0;
    public event Action? OnChange;

    private void NotifyStateChanged() => OnChange?.Invoke();


    // Adicionar
    public Result<CartItem> AddItem(CartItem cartItem)
    {
        int index = _cartItems.FindIndex(ci => ci.StoreItemId == cartItem.StoreItemId);

        if (index != -1)
        {
            try
            {
                var existing = _cartItems[index];
                var updated = existing with { Quantity = existing.Quantity + 1 };

                _cartItems[index] = updated;
                NotifyStateChanged();

                return new Result<CartItem>.Success(updated);
            }
            catch (ArgumentOutOfRangeException aex)
            {
                return new Result<CartItem>.Failure(new Error("INVALID_QUANTITY", aex.Message));
            }
            catch (Exception ex)
            {
                return new Result<CartItem>.Failure(new Error("CART_ITEM_UPDATE_FAILED", ex.Message));
            }
        }
        else
        {
            try
            {
                _cartItems.Add(cartItem);
                NotifyStateChanged();
                return new Result<CartItem>.Success(cartItem);
            }
            catch (Exception ex)
            {
                return new Result<CartItem>.Failure(new Error("CART_ITEM_ADD_FAILED", ex.Message));
            }
        }}



    // Modificar Item salvo no carrinho (Apenas quantidade.)
    public Result<CartItem> ModifyItem(CartItem cartItem)
    {
        int index = _cartItems.FindIndex(ci => ci.StoreItemId == cartItem.StoreItemId);

        if (index == -1)
        {
            return new Result<CartItem>.Failure(new Error("ItemNotFound", "Item não encontrado no carrinho."));
        }

        try
        {
            var updated = _cartItems[index] with { Quantity = cartItem.Quantity };

            _cartItems[index] = updated;
            NotifyStateChanged();

            return new Result<CartItem>.Success(updated);
        }
        catch (ArgumentOutOfRangeException aex)
        {
            return new Result<CartItem>.Failure(new Error("INVALID_QUANTITY", aex.Message));
        }
        catch (Exception ex)
        {
            return new Result<CartItem>.Failure(new Error("CART_ITEM_UPDATE_FAILED", ex.Message));
        }
    }



    // Remover item do carrinho
    public Result<bool> RemoveItem(EntityId<CartItem> entityId)
    {
        var item = _cartItems.FirstOrDefault(ci => ci.Id == entityId);
        if (item == null)
        {
            return new Result<bool>.Failure(new Error("ItemNotFound", "Item não encontrado no carrinho."));
        }

        _cartItems.Remove(item);
        EnsureCheckoutAccessState();
        NotifyStateChanged();
        return new Result<bool>.Success(true);
    }

    public Result<bool> RemoveItem(CartItem entity)
    {
        return RemoveItem(entity.Id);
    }

    public Result<bool> ClearCartList()
    {
        try
        {
            _cartItems.Clear();
            EnsureCheckoutAccessState();
            NotifyStateChanged();
            return new Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return new Result<bool>.Failure(new Error("CART_CLEAR_FAILED", ex.Message));
        }
    }

    public Result<CartItem> DecreaseItemQuantity(EntityId<StoreItem> storeItemId)
    {
        int index = _cartItems.FindIndex(ci => ci.StoreItemId == storeItemId);

        if (index == -1)
        {
            return new Result<CartItem>.Failure(new Error("ItemNotFound", "Item não encontrado no carrinho."));
        }

        try
        {
            var existing = _cartItems[index];

            if (existing.Quantity <= 1)
            {
                _cartItems.RemoveAt(index);
                EnsureCheckoutAccessState();
                NotifyStateChanged();
                return new Result<CartItem>.Success(existing);
            }

            var updated = existing with { Quantity = existing.Quantity - 1 };
            _cartItems[index] = updated;
            NotifyStateChanged();

            return new Result<CartItem>.Success(updated);
        }
        catch (Exception ex)
        {
            return new Result<CartItem>.Failure(new Error("CART_ITEM_UPDATE_FAILED", ex.Message));
        }
    }

    public Result<CartItem> RemoveOneByStoreItemId(EntityId<StoreItem> storeItemId)
    {
        return DecreaseItemQuantity(storeItemId);
    }

    public Result<bool> StartCheckout()
    {
        if (_cartItems.Count == 0)
        {
            return new Result<bool>.Failure(new Error("CartEmpty", "Não é possível iniciar pagamento com carrinho vazio."));
        }

        _paymentAccessGranted = true;
        return new Result<bool>.Success(true);
    }

    public void RevokeCheckoutAccess()
    {
        _paymentAccessGranted = false;
    }

    private void EnsureCheckoutAccessState()
    {
        if (_cartItems.Count == 0)
        {
            _paymentAccessGranted = false;
        }
    }




}


public static class CartRules
{
    public static Result<bool> CanIncreaseQuantity(CartItem CartItem, StoreItem Item)
    {
        if (Item.InStock - CartItem.Quantity + 1 < 0)
        {
            return new Result<bool>
                .Failure(new Error("InvalidQuantity", "Estoque insuficiente para aumentar a quantidade."));
        }

        if (Item.LimitPerCustomer.HasValue && CartItem.Quantity + 1 > Item.LimitPerCustomer.Value)
        {
            return new Result<bool>
                .Failure(new Error("LimitExceeded", "Limite de quantidade por cliente atingido."));
        }

        if (Item.LimitPerCustomer.HasValue && CartItem.Quantity + 1 > Item.LimitPerCustomer.Value)
        {
            return new Result<bool>
                .Failure(new Error("LimitExceeded", "Limite de quantidade por cliente atingido."));
        }

        return new Result<bool>.Success(true);
    }
}

