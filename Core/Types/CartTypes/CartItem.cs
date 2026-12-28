using System.Diagnostics.CodeAnalysis;

namespace PosConsole.Core.Types;

public sealed class CartItem
{
    public Product Product {get; }
    private int _quantity;
    public int Quantity
    {
        get
        {
            return _quantity;
        }
        private set
        {
            if (value < 1) throw new ArgumentOutOfRangeException(nameof(Quantity), $"Wartosc nie moze byc mniejsza lub rowna 1, wartosc argumentu {Quantity}");
            _quantity = value;
        }
    }

    internal CartItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    internal bool ChangeQuantity(int quantity)
    {
        if(quantity < 1)
        {
            return false;
        }
        Quantity = quantity;
        return true;
    }

    public decimal GetSum() => Quantity * Product.Price;




}
