namespace PosConsole.App.Services;

using PosConsole.Core.DataBases;
using PosConsole.Core.Services;
using PosConsole.App.UserInterface;
using PosConsole.App.Screens;


sealed class CashRegister
{
    private readonly IUserInterface _userInterface;
    private readonly ProductService _productService;

    private readonly InitScreen _initScreen;
    private readonly InitService _initService;
    private readonly MainMenuScreen _mainMenuScreen;
    private readonly SaleService _saleService;
    private readonly SaleScreen _saleScreen;
    private readonly ProductMenuScreen _productMenuScreen;
    public CashRegister(string productDBPath, IUserInterface userInterface)
    {
        var productDB = new ProductDataBase(productDBPath);
        _userInterface = userInterface;
        _productService = new ProductService(productDB);
        _initService = new InitService(productDB);
        _initScreen = new InitScreen(_initService);
        _saleService = new SaleService(_productService);
        _saleScreen = new SaleScreen(_saleService);
        _productMenuScreen = new ProductMenuScreen(_productService);
        _mainMenuScreen = new MainMenuScreen(_saleScreen, _productMenuScreen);
    }

    public Task<bool> TryInitializeAsync() => _initScreen.RunAsync();
    public Task RunAsync()  => _mainMenuScreen.RunAsync();
}
