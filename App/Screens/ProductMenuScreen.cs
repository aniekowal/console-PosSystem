namespace PosConsole.App.Screens;

using PosConsole.Core.Services;
using PosConsole.Core.Enums;
using PosConsole.Core.Types;

class ProductMenuScreen
{
    private readonly ProductService _productService;
    public ProductMenuScreen(ProductService productService)
    {
        _productService = productService;
    }

    public async Task RunAsync()
    {
        Console.Clear();
        Console.WriteLine("MENU EDYCJI BAZY PRODUKTOW");
        while (true)
        {
            Console.Write(">");
            string? option = Console.ReadLine();
            if(option == null) continue;

            switch (option.ToLowerInvariant())
            {
                case "save":
                    if(_productService.IsModified()){
                        IOStatus saveStatus;
                        IOStatus clearStatus;
                        (saveStatus,clearStatus) = await _productService.TrySaveAsync();
                        Console.WriteLine($"Status zapisu --- {saveStatus}");
                        if(saveStatus == IOStatus.Success) Console.WriteLine("Zapisz przeszedl pomyslnie");
                        else
                        {
                            Console.WriteLine($"Staus odzysku --- {clearStatus}");
                            Console.WriteLine("Zapis nie powiodl sie");
                        }
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Brak zmian --- nie dokonano zapisu");
                        break;
                    }

                case "exit":
                    if(!_productService.IsModified()) return;

                    else
                    {
                        Console.WriteLine("Brak mozliwosci wyjscia bez zapisu");
                        break;
                    }

                case "add":
                    string? ean = BasicPrompts.AskField("Ean");
                    string? name = BasicPrompts.AskField("Name");
                    string? price = BasicPrompts.AskField("Price");
                    if(string.IsNullOrWhiteSpace(ean) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(price))
                    {
                        Console.WriteLine("Pola nie zostaly uzupelnione");
                        break;
                    }
                    RawProduct rawProduct = new RawProduct(ean.Trim(), name.Trim(), price.Trim());
                    ProductStatus productStatus;
                    AddStatus addStatus;
                    (productStatus, addStatus) = _productService.TryAdd(rawProduct);
                    Console.WriteLine($"Weryfikacja produktu --- {productStatus}");
                    Console.WriteLine($"Dodanie produktu     --- {addStatus}");
                    if(addStatus == AddStatus.Success) Console.WriteLine("Produkt został dodany pomyslnie");
                    else Console.WriteLine("Produkt nie został dodany");
                    break;

                case "help":
                    Console.WriteLine("save - zapisz plik");
                    Console.WriteLine("exit - wyjdz");
                    Console.WriteLine("add - dodaj produkt");
                    Console.WriteLine("edit - edytuj dany produkt");
                    break;
                case "edit":
                    EditProduct();
                    break;
                default:
                    Console.WriteLine("Nie podano poprawnej opcji");
                    break;
            }
        }
    }

    private void EditProduct()
    {
        Console.Write("Wyszukaj produkt po nazwie lub ean [N/E]: ");
        string? searchOption = Console.ReadLine();
        Product? product;
        RawProduct rawProduct;
        if (string.IsNullOrWhiteSpace(searchOption))
        {
            Console.WriteLine("Pole nie moze byc puste");
            return;
        }
        if(string.Equals(searchOption, "e", StringComparison.OrdinalIgnoreCase))
        {
            string? ean = BasicPrompts.AskField("Ean");
            if(string.IsNullOrWhiteSpace(ean))
            {
                Console.Write("Pole nie moze byc puste");
                return;
            }
            product = _productService.SearchByEan(ean.Trim());
            if(product == null)
            {
                Console.WriteLine("Produkt nie zostal znaleziony");
                return;
            }
        }
        else if(string.Equals(searchOption, "n", StringComparison.OrdinalIgnoreCase))
        {
            string? name = BasicPrompts.AskField("Nazwa");
            if(string.IsNullOrWhiteSpace(name))
            {
                Console.Write("Pole nie moze byc puste");
                return;
            }
            List<Product> tabProduct = _productService.SearchByName(name);
            int tabLenght = tabProduct.Count();
            if (tabLenght == 0)
            {
                Console.WriteLine("Produkt nie zostal znaleziony");
                return;
            }
            else if(tabLenght == 1)
            {
                product = tabProduct.First();

            }
            else if(tabLenght > 20)
            {
                Console.WriteLine("Znaleziono za duzo elementow, zmniejsz kryteria");
                return;
            }
            else
            {
                int counter = 0;
                foreach(Product item in tabProduct)
                {
                    Console.WriteLine($"#{counter++} --- {item.Name} - {item.Ean}");
                }
                Console.Write("Wybiesz element: ");
                string? strOption = Console.ReadLine();
                int option;
                if(!int.TryParse(strOption, out option) || option < 0 || option > counter-1)
                {
                    Console.WriteLine("Nie wybrano poprawnej opcji");
                    return;
                }
                product = tabProduct[option];
            }
        }
        else
        {
            Console.WriteLine("Nie podano poprawnej opcji");
            return;
        }

        rawProduct = new RawProduct(product.Ean, product.Name, product.Price.ToString());
        Console.WriteLine("Wybrano produkt");
        Console.WriteLine($"{product.Name} --- {product.Ean} --- {product.Price}");

        while (true)
        {
            Console.Write("[EDIT]> ");
            string? option = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(option)) continue;
            switch (option.ToLowerInvariant())
            {
                case "discard":
                    return;
                case "help":
                    Console.WriteLine("discard - porzuc edycje");
                    Console.WriteLine("diff - pokarz zmiane");
                    Console.WriteLine("chagne [ean/name/price] - zmiana danego pola");
                    Console.WriteLine("replace - zmien stary product na nowy");
                    break;
                case "diff":
                    Console.WriteLine($"Name: {product.Name} -> {rawProduct.Name}");
                    Console.WriteLine($"Ean:  {product.Ean} -> {rawProduct.Ean}");
                    Console.WriteLine($"Price:{product.Price} -> {rawProduct.Price}");
                   break;
                case "change ean":
                    string? ean = BasicPrompts.AskField("Ean");
                    if (string.IsNullOrWhiteSpace(ean))
                    {
                        Console.WriteLine("Nie podano poprawnie ean");
                    }
                    else
                    {
                        rawProduct = new RawProduct(ean.Trim(), rawProduct.Name, rawProduct.Price);
                    }
                    break;
                case "change name":
                    string? name = BasicPrompts.AskField("Name");
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Nie podano poprawnie nazwy");
                    }
                    else
                    {
                        rawProduct = new RawProduct(rawProduct.Ean, name.Trim(), rawProduct.Price);
                    }
                    break;
                case "change price":
                    string? price = BasicPrompts.AskField("Price");
                    if (string.IsNullOrWhiteSpace(price))
                    {
                        Console.WriteLine("Nie podano poprawnie ceny");
                    }
                    else
                    {
                        rawProduct = new RawProduct(rawProduct.Ean, rawProduct.Name, price.Trim());
                    }
                    break;
                case "replace":
                    ProductStatus productStatus;
                    ReplaceStatus replaceStatus;
                    (productStatus, replaceStatus) = _productService.TryReplace(product, rawProduct);

                    Console.WriteLine($"Weryfikacja produktu --- {productStatus}");
                    Console.WriteLine($"Zmiana produktu     --- {replaceStatus}");
                    if(replaceStatus == ReplaceStatus.Success) Console.WriteLine("Produkt został zmieniony pomyslnie");
                    else Console.WriteLine("Produkt nie został zmieniony");

                    if(replaceStatus == ReplaceStatus.Success)
                    {
                        return;
                    }
                    else
                    {
                        break;
                    }
                case "delete":
                    if(!BasicPrompts.AskBool("Czy chesz usunac ten produkt")) break;
                    DeleteStatus deleteStatus = _productService.TryDelete(product);

                    Console.WriteLine($"Usuwanie produktu --- {deleteStatus}");
                    if(deleteStatus == DeleteStatus.Success) Console.WriteLine("Produkt został usuniety");
                    else Console.WriteLine("Produkt nie został usuniety");

                    if(deleteStatus == DeleteStatus.Success)
                    {
                        return;
                    }
                    else
                    {
                        break;
                    }
                default:
                    Console.WriteLine("Nie podano poprawnej opcji");
                    break;
            }

        }
    }
}
