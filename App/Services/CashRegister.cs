namespace PosConsole.App.Services;

using PosConsole.Core.DataBases;
using PosConsole.Core.Services;
using PosConsole.App.UserInterface;
using PosConsole.App.Screens;


sealed class CashRegister
{
    private readonly IUserInterface _userInterface;
    private readonly ProductService _productService;
    private readonly InitializationService _initializationService;
    private readonly MainMenuScreen _mainMenuScreen;
    private readonly SaleService _saleService;
    private readonly ProductMenuScreen _productMenuScreen;
    public CashRegister(string productDBPath, IUserInterface userInterface)
    {
        var productDB = new ProductDataBase(productDBPath);
        _userInterface = userInterface;
        _productService = new ProductService(productDB);
        _initializationService = new InitializationService(productDB, userInterface);
        _saleService = new SaleService(_productService, userInterface);
        _productMenuScreen = new ProductMenuScreen(_productService);
        _mainMenuScreen = new MainMenuScreen(_saleService, _productMenuScreen);
    }

    public Task<bool> TryInitializeAsync() => _initializationService.TryInitializeAsync();
    public Task RunAsync()  => _mainMenuScreen.RunAsync();
}
