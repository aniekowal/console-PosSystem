namespace posConsole.DataBases;
using posConsole.Types;
using posConsole.DataBases;

sealed class ProductDataBase: DataBaseJson<Product>
{
    internal ProductDataBase(string path) : base(path) {}


}