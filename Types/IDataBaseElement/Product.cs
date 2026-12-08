namespace posConsole.Types;

sealed class Product: IDataBaseItem<Product>
{
    public string Name {get;}
    public decimal Price {get; }
    public long Ean {get; }

    public Product(string name, decimal price, long ean)
    {
        Name = name;
        Price = price;
        Ean = ean;
    }

    public static ProductStatus ValidateData(string name, decimal price, long ean)
    {
        if(ean>=Math.Pow(10,14) || ean <=0) return ProductStatus.InvalidEan;
        if(name.IsWhiteSpace()) return ProductStatus.InvalidName;
        if(price<=0) return ProductStatus.InvalidPrice;
        return ProductStatus.Success;
    }

    public bool Equals(Product? other)
    {
        return other != null &&
                string.Equals(Name, other.Name) &&
                Ean == other.Ean &&
                Price == other.Price;
    }

    public override bool Equals(object? obj)
    {
        if(obj is Product product) return Equals(product);
        else return false;
    }

    public override int GetHashCode() => HashCode.Combine(Name ,Price , Ean);    

    static public Func<Product, bool> MatchesEan(long EAN)
    {
        return product => product.Ean == EAN;
    }

    static public Func<Product, bool> MatchesName(string name)
    {
        return product => product.Name.Contains(name, StringComparison.OrdinalIgnoreCase);
    }
}