namespace PosConsole.Core.Types;

internal sealed class Cart
{
    private List<CartItem> _cartItems;

    internal Cart()
    {
        _cartItems = new List<CartItem>();
    }

    internal bool TryAdd(Product product, int quantity=1)
    {
        if(quantity < 1) return false;
        CartItem? existing = _cartItems.FirstOrDefault(x => x.Product == product);
        if(existing == null)
        {
            _cartItems = _cartItems.Append(new CartItem(product, quantity)).ToList();
            return true;
        }
        else
        {
            existing.ChangeQuantity(existing.Quantity+quantity);
            return true;
        }
    }

    internal void Delete(CartItem item) => _cartItems.Remove(item);

    internal bool TryChangeQuantity(CartItem item, int quantity) => item.ChangeQuantity(quantity);

    internal IReadOnlyList<CartItem> ReturnReadOnlyList() => _cartItems.AsReadOnly();

    internal decimal GetSum() => _cartItems.Sum(x => x.GetSum());
}
