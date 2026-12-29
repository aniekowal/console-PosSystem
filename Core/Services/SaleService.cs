using System.Runtime.CompilerServices;
using PosConsole.Core.DataBases;
using PosConsole.Core.Enums;
using PosConsole.Core.Types;

namespace PosConsole.Core.Services;

sealed public class SaleService
{
    private Cart _cart;
    private ProductService _productService;

    public SaleService(ProductService productService)
    {
        _cart = new Cart();
        _productService = productService;
    }

    public IReadOnlyList<CartItem> ReturnReadOnlyList() => _cart.ReturnReadOnlyList();

    public SaleStatus TryAdd(string ean, int quantity = 1)
    {
        Product? product = _productService.SearchByEan(ean);
        if(product == null) return SaleStatus.ItemNotFound;
        bool added = _cart.TryAdd(product, quantity);
        if(added) return SaleStatus.Success;
        else return SaleStatus.InvalidQuantity;
    }

    public SaleStatus TryAdd(Product product, int quantity=1)
    {
        bool added = _cart.TryAdd(product, quantity);
        if(added) return SaleStatus.Success;
        else return SaleStatus.InvalidQuantity;
    }

    public void Delete(CartItem item) => _cart.Delete(item);
    public SaleStatus TryChangeQuantity(CartItem item,int quantity)
    {
        if(_cart.TryChangeQuantity(item,quantity)) return SaleStatus.Success;
        else return SaleStatus.InvalidQuantity;
    }
    public decimal GetSum() => _cart.GetSum();

    public void NewCart() => _cart = new Cart();
}
