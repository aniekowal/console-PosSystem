namespace posConsole.Services;

using System.Runtime.InteropServices;
using posConsole.UserInterface;

class SaleService
{
    private readonly ProductService _productService;
    private readonly IUserInterface _userInterface;

    public SaleService(ProductService productService, IUserInterface userInterface)
    {
        _productService = productService;
        _userInterface = userInterface;
    }

    public bool Run()
    {
        _userInterface.PrintNotImplemented("SALEOPERATIONS");
        return false;
    }
}
