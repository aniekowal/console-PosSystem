namespace posConsole.Services;

using posConsole.DataBases;
using posConsole.UserInterface;
sealed class CashRegister
{
    private readonly IUserInterface _userInterface;
    private readonly ProductService _productService;
    private readonly InitializationService _initializationService;
    public CashRegister(string productDBPath, IUserInterface userInterface)
    {
        var productDB = new ProductDataBase(productDBPath);
        _userInterface = userInterface;
        _productService = new ProductService(productDB);
        _initializationService = new InitializationService(productDB, userInterface);
    }

    public Task<bool> TryInitializeAsync() => _initializationService.TryInitializeAsync();

}
