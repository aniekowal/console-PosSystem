namespace posConsole.Services;
using posConsole.DataBases;
using posConsole.Types;
class ProductService
{
    private readonly ProductDataBase _productDB;

    public ProductService(ProductDataBase productDB)
    {
        _productDB = productDB;
    }

    public (ProductStatus,AddStatus) TryAdd(RawProduct rawProduct)
    {
        decimal tempPrice;
        if(!decimal.TryParse(rawProduct.Price, out tempPrice)) return (ProductStatus.InvalidPrice, AddStatus.NotStarted);
        ProductStatus productStatus = Product.ValidateData(rawProduct.Name,tempPrice,rawProduct.Ean);
        if(productStatus != ProductStatus.Success) return (productStatus,AddStatus.NotStarted);

        AddStatus addStatus = _productDB.TryAdd(new Product(rawProduct.Name,tempPrice,rawProduct.Ean));
        return (productStatus,addStatus);

    }

    public DeleteStatus TryDelete(Product item) => _productDB.TryDelete(item);


    public Product? SearchByEan(string ean) => _productDB.Where(Product.MatchesEan(ean)).FirstOrDefault();
    public List<Product> SearchByName(string name) => _productDB.Where(Product.MatchesName(name));

    public Task<(IOStatus, IOStatus)> TrySaveAsync() => _productDB.TrySaveAsync();

}
