namespace PosConsole.Core.DataBases;
using PosConsole.Core.Types;
using PosConsole.Core.Enums;
sealed public class ProductDataBase: DataBaseJson<Product>
{
    public ProductDataBase(string path) : base(path) {}

    public override AddStatus TryAdd(Product item)
    {
        if(GetList().Any(u => string.Equals(u.Ean,item.Ean)))
        {
            return AddStatus.ExistingKey ;
        }
        else return base.TryAdd(item);
    }

    public override DeleteStatus TryDelete(Product item)
    {
        return base.TryDelete(item);
    }
}
