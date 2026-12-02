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
}