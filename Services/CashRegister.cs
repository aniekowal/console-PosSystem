namespace posConsole.Services;

using posConsole.DataBases;
using posConsole.UserInterface;
sealed class CashRegister
{
    private readonly IUserInterface _userInterface;
    private readonly ProductService _productService;
    private readonly InitializationService _initializationService;
    private readonly NavigationService _navigationService;
    private readonly SaleService _saleOperationService;
    public CashRegister(string productDBPath, IUserInterface userInterface)
    {
        var productDB = new ProductDataBase(productDBPath);
        _userInterface = userInterface;
        _productService = new ProductService(productDB);
        _initializationService = new InitializationService(productDB, userInterface);
        _saleOperationService = new SaleService(_productService, userInterface);
        _navigationService = new NavigationService(userInterface, _saleOperationService);
    }

    public Task<bool> TryInitializeAsync() => _initializationService.TryInitializeAsync();
}
