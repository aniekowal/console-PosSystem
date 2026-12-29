using PosConsole.Core.DataBases;
using PosConsole.Core.Enums;
using PosConsole.Core.Services;
using PosConsole.Core.Types;

namespace PosConsole.Core.Tests;

public sealed class SaleServiceTest
{
    private readonly string _path = Directory.CreateTempSubdirectory().FullName;
    private readonly ProductService _productService;
    private readonly SaleService _saleService;


    public SaleServiceTest()
    {
        ProductDataBase productDataBase = new ProductDataBase(_path);
        _productService = new ProductService(productDataBase);
        _saleService = new SaleService(_productService);
    }

    [Theory]
    [InlineData("5901234123457", true, 2,true)]
    [InlineData ("5900000000015",true , 1 ,true)]
    [InlineData("5900000000022", false , 2 ,true)]
    [InlineData("5900000000015", true , -1 , false)]
    [InlineData("5900000000015", true , 0 , false)]
    [InlineData("5900000000022", false , -1 , false)]
    public void TryAdd_Ean(string ean, bool validEan, int quantity, bool validQuantity)
    {
        (ProductStatus ps1, AddStatus as1) = _productService.TryAdd(new RawProduct("5901234123457","aaa","1,99"));
        (ProductStatus ps2, AddStatus as2) = _productService.TryAdd(new RawProduct("5900000000015","bbb","2,99"));
        Assert.Equal(ProductStatus.Success, ps1);
        Assert.Equal(ProductStatus.Success, ps2);
        Assert.Equal(AddStatus.Success, as1);
        Assert.Equal(AddStatus.Success, as2);

        SaleStatus saleStatus = _saleService.TryAdd(ean,quantity);

        if(!validEan)
        {
            Assert.Equal(SaleStatus.ItemNotFound, saleStatus);
            Assert.Empty(_saleService.ReturnReadOnlyList());
        }
        else if(!validQuantity)
        {
            Assert.Equal(SaleStatus.InvalidQuantity, saleStatus);
            Assert.Empty(_saleService.ReturnReadOnlyList());
        }
        else
        {
            Assert.Equal(SaleStatus.Success, saleStatus);
            Assert.Contains(_saleService.ReturnReadOnlyList(), x => x.Product.Ean == ean && x.Quantity == quantity);
        }

    }

    [Theory]
    [InlineData(2,true)]
    [InlineData (1,true)]
    [InlineData(0,false)]
    [InlineData(-1,false)]
    public void TryEan_Product(int quantity, bool validQuantity)
    {
        RawProduct rawProduct = new RawProduct("5901234123457","aaa","1,99");
        (ProductStatus ps1, AddStatus as1) = _productService.TryAdd(rawProduct);
        Assert.Equal(ProductStatus.Success, ps1);
        Assert.Equal(AddStatus.Success, as1);
        Product? product = _productService.SearchByEan("5901234123457");

        Assert.NotNull(product);
        SaleStatus saleStatus = _saleService.TryAdd(product,quantity);

        if(!validQuantity)
        {
            Assert.Equal(SaleStatus.InvalidQuantity, saleStatus);
            Assert.Empty(_saleService.ReturnReadOnlyList());
        }
        else
        {
            Assert.Equal(SaleStatus.Success, saleStatus);
            Assert.Contains(_saleService.ReturnReadOnlyList(), x => x.Product == product && x.Quantity == quantity);
        }
    }

    [Theory]
    [InlineData(2,true)]
    [InlineData (1,true)]
    [InlineData(0,false)]
    [InlineData(-1,false)]
    public void TryChangeQuantity_Test(int quantity, bool validQuantity)
    {
        RawProduct rawProduct = new RawProduct("5901234123457","aaa","1,99");
        (ProductStatus ps1, AddStatus as1) = _productService.TryAdd(rawProduct);
        Assert.Equal(ProductStatus.Success, ps1);
        Assert.Equal(AddStatus.Success, as1);

        SaleStatus saleStatus1 = _saleService.TryAdd("5901234123457");
        Assert.Equal(SaleStatus.Success, saleStatus1);


        CartItem item = _saleService.ReturnReadOnlyList().First();
        SaleStatus saleStatus2 =  _saleService.TryChangeQuantity(item, quantity);

        if(validQuantity == true)
        {
            Assert.Equal(SaleStatus.Success,saleStatus2);
            Assert.Equal(quantity,_saleService.ReturnReadOnlyList().First().Quantity);
        }
        else
        {
            Assert.Equal(SaleStatus.InvalidQuantity,saleStatus2);
            Assert.Equal(1,_saleService.ReturnReadOnlyList().First().Quantity);
        }
    }

}
