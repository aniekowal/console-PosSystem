namespace PosConsole.Core.Services;
using PosConsole.Core.DataBases;
using PosConsole.Core.Enums;
using PosConsole.Core.Types;
public sealed class ProductService
{
    private readonly ProductDataBase _productDB;

    public ProductService(ProductDataBase productDB)
    {
        _productDB = productDB;
    }

    public (ProductStatus, AddStatus) TryAdd(RawProduct rawProduct)
    {
        decimal tempPrice;
        if(!decimal.TryParse(rawProduct.Price, out tempPrice)) return (ProductStatus.InvalidPrice, AddStatus.NotStarted);
        ProductStatus productStatus = Product.ValidateData(rawProduct.Name,tempPrice,rawProduct.Ean);
        if(productStatus != ProductStatus.Success) return (productStatus,AddStatus.NotStarted);

        AddStatus addStatus = _productDB.TryAdd(new Product(rawProduct.Name,tempPrice,rawProduct.Ean));
        return (productStatus,addStatus);

    }

    public (ProductStatus, ReplaceStatus) TryReplace(Product product, RawProduct rawProduct)
    {
        decimal tempPrice;
        if(!decimal.TryParse(rawProduct.Price, out tempPrice)) return (ProductStatus.InvalidPrice, ReplaceStatus.NotStarted);
        ProductStatus productStatus = Product.ValidateData(rawProduct.Name,tempPrice,rawProduct.Ean);
        if(productStatus != ProductStatus.Success) return (productStatus, ReplaceStatus.NotStarted);



        if(product.Ean != rawProduct.Ean)
        {
            if(SearchByEan(rawProduct.Ean)!=null) return (productStatus, ReplaceStatus.ExistingEan);
        }
        Product newProduct = new Product(rawProduct.Name,tempPrice,rawProduct.Ean);
        if(newProduct.Equals(product))
        {
            return (ProductStatus.Success, ReplaceStatus.NothingChange);
        }
        DeleteStatus deleteStatus = _productDB.TryDelete(product);
        AddStatus addStatus = _productDB.TryAdd(newProduct);
        if(deleteStatus == DeleteStatus.Success && addStatus == AddStatus.Success)
        {
            return (ProductStatus.Success, ReplaceStatus.Success);
        }
        else
        {
            return (ProductStatus.Success, ReplaceStatus.SaveCorupted);
        }

    }

    public DeleteStatus TryDelete(Product item) => _productDB.TryDelete(item);


    public Product? SearchByEan(string ean) => _productDB.Where(Product.MatchesEan(ean)).FirstOrDefault();
    public List<Product> SearchByName(string name) => _productDB.Where(Product.MatchesName(name));

    public Task<(IOStatus, IOStatus)> TrySaveAsync() => _productDB.TrySaveAsync();

    public bool IsModified() => _productDB.IsModified();
}
