namespace posConsole.DataBases;
using posConsole.Types;

sealed class ProductDataBase: DataBaseJson<Product>
{
    internal ProductDataBase(string path) : base(path) {}

    public override bool TryAdd(Product item)
    {
        if(GetList().Any(u => u.Ean == item.Ean))
        {
            return false;
        }
        else return base.TryAdd(item);
    }
}