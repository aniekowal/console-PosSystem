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
        Console.WriteLine("PRODUCT DATABASE MENU");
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
                        Console.WriteLine($"Save status --- {saveStatus}");
                        if(saveStatus == IOStatus.Success) Console.WriteLine("Saved successfully");
                        else
                        {
                            Console.WriteLine($"Cleanup status --- {clearStatus}");
                            Console.WriteLine("Save failed");
                        }
                        break;
                    }
                    else
                    {
                        Console.WriteLine("No changes --- nothing was saved");
                        break;
                    }

                case "exit":
                    if(!_productService.IsModified()) return;

                    else
                    {
                        Console.WriteLine("Cannot exit with unsaved changes");
                        break;
                    }

                case "add":
                    string? ean = BasicPrompts.AskField("Ean");
                    string? name = BasicPrompts.AskField("Name");
                    string? price = BasicPrompts.AskField("Price");
                    if(string.IsNullOrWhiteSpace(ean) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(price))
                    {
                        Console.WriteLine("All fields are required");
                        break;
                    }
                    RawProduct rawProduct = new RawProduct(ean.Trim(), name.Trim(), price.Trim());
                    ProductStatus productStatus;
                    AddStatus addStatus;
                    (productStatus, addStatus) = _productService.TryAdd(rawProduct);
                    Console.WriteLine($"Product validation --- {productStatus}");
                    Console.WriteLine($"Product add        --- {addStatus}");
                    if(addStatus == AddStatus.Success) Console.WriteLine("Product added successfully");
                    else Console.WriteLine("Product was not added");
                    break;

                case "help":
                    Console.WriteLine("save - save changes to file");
                    Console.WriteLine("exit - leave this menu");
                    Console.WriteLine("add - add a product");
                    Console.WriteLine("edit - edit a product");
                    break;
                case "edit":
                    EditProduct();
                    break;
                default:
                    Console.WriteLine("Invalid option");
                    break;
            }
        }
    }

    private void EditProduct()
    {
        Console.Write("Search product by name or EAN [N/E]: ");
        string? searchOption = Console.ReadLine();
        Product? product;
        RawProduct rawProduct;
        if (string.IsNullOrWhiteSpace(searchOption))
        {
            Console.WriteLine("Field cannot be empty");
            return;
        }
        if(string.Equals(searchOption, "e", StringComparison.OrdinalIgnoreCase))
        {
            string? ean = BasicPrompts.AskField("Ean");
            if(string.IsNullOrWhiteSpace(ean))
            {
                Console.Write("Field cannot be empty");
                return;
            }
            product = _productService.SearchByEan(ean.Trim());
            if(product == null)
            {
                Console.WriteLine("Product not found");
                return;
            }
        }
        else if(string.Equals(searchOption, "n", StringComparison.OrdinalIgnoreCase))
        {
            string? name = BasicPrompts.AskField("Name");
            if(string.IsNullOrWhiteSpace(name))
            {
                Console.Write("Field cannot be empty");
                return;
            }
            List<Product> tabProduct = _productService.SearchByName(name);
            int tabLenght = tabProduct.Count();
            if (tabLenght == 0)
            {
                Console.WriteLine("Product not found");
                return;
            }
            else if(tabLenght == 1)
            {
                product = tabProduct.First();

            }
            else if(tabLenght > 20)
            {
                Console.WriteLine("Too many results, narrow your search");
                return;
            }
            else
            {
                int counter = 0;
                foreach(Product item in tabProduct)
                {
                    Console.WriteLine($"#{counter++} --- {item.Name} - {item.Ean}");
                }
                Console.Write("Choose an item: ");
                string? strOption = Console.ReadLine();
                int option;
                if(!int.TryParse(strOption, out option) || option < 0 || option > counter-1)
                {
                    Console.WriteLine("Invalid option");
                    return;
                }
                product = tabProduct[option];
            }
        }
        else
        {
            Console.WriteLine("Invalid option");
            return;
        }

        rawProduct = new RawProduct(product.Ean, product.Name, product.Price.ToString());
        Console.WriteLine("Selected product");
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
                    Console.WriteLine("discard - discard changes");
                    Console.WriteLine("diff - show changes");
                    Console.WriteLine("change [ean/name/price] - change the given field");
                    Console.WriteLine("replace - replace the old product with the new one");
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
                        Console.WriteLine("Invalid EAN");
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
                        Console.WriteLine("Invalid name");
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
                        Console.WriteLine("Invalid price");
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

                    Console.WriteLine($"Product validation --- {productStatus}");
                    Console.WriteLine($"Product replace    --- {replaceStatus}");
                    if(replaceStatus == ReplaceStatus.Success) Console.WriteLine("Product replaced successfully");
                    else Console.WriteLine("Product was not replaced");

                    if(replaceStatus == ReplaceStatus.Success)
                    {
                        return;
                    }
                    else
                    {
                        break;
                    }
                case "delete":
                    if(!BasicPrompts.AskBool("Do you want to delete this product? [y/n]")) break;
                    DeleteStatus deleteStatus = _productService.TryDelete(product);

                    Console.WriteLine($"Product delete --- {deleteStatus}");
                    if(deleteStatus == DeleteStatus.Success) Console.WriteLine("Product deleted");
                    else Console.WriteLine("Product was not deleted");

                    if(deleteStatus == DeleteStatus.Success)
                    {
                        return;
                    }
                    else
                    {
                        break;
                    }
                default:
                    Console.WriteLine("Invalid option");
                    break;
            }

        }
    }
}
