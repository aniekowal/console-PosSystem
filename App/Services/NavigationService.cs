namespace PosConsole.App.Services;

using PosConsole.App.UserInterface;
using PosConsole.App.Enums;
using PosConsole.App.Screens;

class NavigationService
{
    private readonly IUserInterface _userInterface;
    private readonly SaleService _saleService;
    private readonly ProductMenuScreen _productManagementService;
    private ServiceSelector _serviceSelector;

    public NavigationService(SaleService saleService, ProductMenuScreen productManagementService, IUserInterface userInterface )
    {
        _userInterface = userInterface;
        _saleService = saleService;
        _productManagementService = productManagementService;
        _serviceSelector = ServiceSelector.NotSelected;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            switch (_serviceSelector)
            {
                case ServiceSelector.NotSelected:
                    _serviceSelector = ServiceSelector.MainMenu;
                    break;
                case ServiceSelector.MainMenu:
                    _serviceSelector = Menu();
                    break;
                case ServiceSelector.SaleOperation:
                    bool continueServise = _saleService.Run();
                    if(!continueServise) _serviceSelector = ServiceSelector.MainMenu;
                    break;
                case ServiceSelector.ChangeProductDB:
                    await _productManagementService.RunAsync();
                    _serviceSelector = ServiceSelector.MainMenu;
                    break;
                case ServiceSelector.ShutdownSystem:
                    return;
                default:
                    _serviceSelector = ServiceSelector.MainMenu;
                    break;

            }
        }
    }

    private ServiceSelector Menu()
    {
        _userInterface.SetupMenu();
        return _userInterface.AskMenuOpton();
    }

}
