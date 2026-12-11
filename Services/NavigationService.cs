namespace posConsole.Services;
using posConsole.UserInterface;
using posConsole.Types;
class NavigationService
{
    private readonly IUserInterface _userInterface;
    private readonly SaleService _saleOperationService;
    private ServiceSelector _serviceSelector;

    public NavigationService(IUserInterface userInterface, SaleService saleOperationService)
    {
        _userInterface = userInterface;
        _saleOperationService = saleOperationService;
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
                    bool continueServise = _saleOperationService.Run();
                    if(!continueServise) _serviceSelector = ServiceSelector.MainMenu;
                    break;
                case ServiceSelector.ChangeProductDB:
                    throw new NotImplementedException();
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
