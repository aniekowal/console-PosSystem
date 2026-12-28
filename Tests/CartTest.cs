using PosConsole.Core.Types;

namespace PosConsole.Core.Tests;

public class CartTest
{
    private readonly Cart _cart;

    public CartTest()
    {
        _cart = new Cart();
    }

    [Fact]
    public void TryAdd_CorrectProduct()
    {
        Product product = new Product("abc",9.99m,"5901234123457");
        bool added = _cart.TryAdd(product);
        Assert.True(added);
        Assert.Contains(_cart.ReturnReadOnlyList(), x => x.Product.Equals(product) && x.Quantity==1);
    }

    [Fact]
    public void TryAdd_MultipleItems()
    {
        Product product1 = new Product("abc",9.99m,"5901234123457");
        Product product2 = new Product("ccd",9.99m,"5900000000015");
        bool added1 = _cart.TryAdd(product1, 5);
        bool added2 = _cart.TryAdd(product2, 4);
        bool added3 = _cart.TryAdd(product1, 2);
        bool added4 = _cart.TryAdd(product2, 4);

        Assert.True(added1);
        Assert.True(added2);
        Assert.True(added3);
        Assert.True(added4);

        Assert.True(_cart.ReturnReadOnlyList().Count()==2);
        Assert.Contains(_cart.ReturnReadOnlyList(), x => x.Product.Equals(product1) && x.Quantity == 7);
        Assert.Contains(_cart.ReturnReadOnlyList(), x => x.Product.Equals(product2) && x.Quantity == 8);
    }

    [Theory]
    [InlineData(2,true)]
    [InlineData (1,true)]
    [InlineData(0,false)]
    [InlineData(-1,false)]
    public void TryAdd_QuantityTest(int quantity, bool expected)
    {
        Product product = new Product("abc",9.99m,"5901234123457");
        bool added = _cart.TryAdd(product, quantity);

        Assert.Equal(expected, added);
        if(expected) Assert.Single(_cart.ReturnReadOnlyList());
        else Assert.Empty(_cart.ReturnReadOnlyList());
    }

    [Fact]
    public void Delete()
    {
       Product product = new Product("abc",9.99m,"5901234123457");
       bool added = _cart.TryAdd(product, 4);
        Assert.True(added);
       _cart.Delete(_cart.ReturnReadOnlyList().First());
       Assert.Empty(_cart.ReturnReadOnlyList());
    }

    [Theory]
    [InlineData(2,true)]
    [InlineData (1,true)]
    [InlineData(0,false)]
    [InlineData(-1,false)]
    public void TryChangeQuantity_QuantityTest(int quantity, bool expected)
    {
        Product product = new Product("abc",9.99m,"5901234123457");
        bool added = _cart.TryAdd(product, 1);
        Assert.True(added);

        bool changed = _cart.TryChangeQuantity(_cart.ReturnReadOnlyList().First(), quantity);
        Assert.Equal(changed,expected);
        if(expected) Assert.True(_cart.ReturnReadOnlyList().First().Quantity == quantity);
        else Assert.True(_cart.ReturnReadOnlyList().First().Quantity == 1);

    }

    [Fact]
    public void GetSum_TestValidSum()
    {
        Product product1 = new Product("abc",9.99m,"5901234123457");
        Product product2 = new Product("ccd",2.99m,"5900000000015");
        bool added1 = _cart.TryAdd(product1, 5);
        bool added2 = _cart.TryAdd(product2, 4);
        Assert.True(added1);
        Assert.True(added2);

        decimal sum = _cart.GetSum();
        decimal expectedSum = 0;
        foreach (var item in _cart.ReturnReadOnlyList())
        {
            expectedSum += item.Product.Price * item.Quantity;
        }
        Assert.Equal(sum, expectedSum);
    }
}
