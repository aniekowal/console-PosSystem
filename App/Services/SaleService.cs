namespace PosConsole.App.Services;

using PosConsole.Core.Services;
using PosConsole.App.UserInterface;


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
