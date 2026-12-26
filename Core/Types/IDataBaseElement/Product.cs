namespace PosConsole.Core.Types;
using PosConsole.Core.Enums;

sealed public class Product: IDataBaseItem<Product>
{
    public string Name {get;}
    public decimal Price {get; }
    public string Ean {get; }

    public Product(string name, decimal price, string ean)
    {
        Name = name;
        Price = price;
        Ean = ean;
    }

    public static ProductStatus ValidateData(string name, decimal price, string ean)
    {
        foreach(char item in ean)
        {
            if(!char.IsAsciiDigit(item)) return ProductStatus.InvalidEan;
        }
        if(name.IsWhiteSpace()) return ProductStatus.InvalidName;
        if(price<=0) return ProductStatus.InvalidPrice;

        if (ean.Length == 8)
        {
            int sum = 0;
            for(int i=0; i<7; i++)
            {
                if(i%2==1) sum+=int.Parse(ean[i].ToString());
                else sum+=3*int.Parse(ean[i].ToString());
            }
            if ((10 - sum % 10)%10 != (ean[7]-'0')) return ProductStatus.InvalidEanControlSum;

        }
        else if (ean.Length == 13)
        {
            int sum = 0;
            for(int i=0; i<12; i++)
            {
                if(i%2==0) sum+=int.Parse(ean[i].ToString());
                else sum+=3*int.Parse(ean[i].ToString());
            }
            if ((10 - sum % 10)%10 != (ean[12]-'0')) return ProductStatus.InvalidEanControlSum;
        }
        else
        {
            return ProductStatus.InvalidEanLength;
        }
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

    static public Func<Product, bool> MatchesEan(string EAN)
    {
        return product => string.Equals(product.Ean,EAN);
    }

    static public Func<Product, bool> MatchesName(string name)
    {
        return product => product.Name.Contains(name, StringComparison.OrdinalIgnoreCase);
    }
}
