namespace posConsole.Services;

using posConsole.Types;
using posConsole.UserInterface;

class ProductManagementService
{
    private readonly IUserInterface _userInterface;
    private readonly ProductService _productService;

    public ProductManagementService(ProductService productService, IUserInterface userInterface)
    {
        _productService = productService;
        _userInterface = userInterface;
    }

    public async Task RunAsync()
    {
        _userInterface.PrintNotImplemented("PRODUCTMANAGEMENT");
        return;
    }
}
