namespace PosConsole.App.Services;

using PosConsole.Core.DataBases;
using PosConsole.Core.Services;
using PosConsole.App.UserInterface;


sealed class CashRegister
{
    private readonly IUserInterface _userInterface;
    private readonly ProductService _productService;
    private readonly InitializationService _initializationService;
    private readonly NavigationService _navigationService;
    private readonly SaleService _saleService;
    private readonly ProductManagementService _productManagementService;
    public CashRegister(string productDBPath, IUserInterface userInterface)
    {
        var productDB = new ProductDataBase(productDBPath);
        _userInterface = userInterface;
        _productService = new ProductService(productDB);
        _initializationService = new InitializationService(productDB, userInterface);
        _saleService = new SaleService(_productService, userInterface);
        _productManagementService = new ProductManagementService(_productService, userInterface);
        _navigationService = new NavigationService(_saleService, _productManagementService, userInterface);
    }

    public Task<bool> TryInitializeAsync() => _initializationService.TryInitializeAsync();
    public Task RunAsync()  => _navigationService.RunAsync();
}
