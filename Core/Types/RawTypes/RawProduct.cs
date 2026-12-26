namespace PosConsole.Core.Types;
public record RawProduct
{
    public string Ean;
    public string Name;
    public string Price;

    public RawProduct(string ean, string name, string price)
    {
        Ean = ean;
        Name = name;
        Price = price;
    }
}
