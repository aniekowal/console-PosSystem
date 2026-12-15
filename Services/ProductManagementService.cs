namespace posConsole.Services;

using System.Security.Cryptography.X509Certificates;
using posConsole.Types;
using posConsole.UserInterface;

class ProductManagementService
{
    private readonly IUserInterface _userInterface;
    private readonly ProductService _productService;
    private bool _isModified;

    public ProductManagementService(ProductService productService, IUserInterface userInterface)
    {
        _productService = productService;
        _userInterface = userInterface;
    }

    public async Task RunAsync()
    {
        _isModified = false;
         _userInterface.SetupPMMenu();
        while (true)
        {
            PMOption option = _userInterface.AskPMOption();
            switch (option)
            {
                case PMOption.Save:
                    if(_isModified == true){
                        IOStatus saveStatus;
                        IOStatus clearStatus;
                        (saveStatus,clearStatus) = await _productService.TrySaveAsync();
                        _userInterface.PrintPMSaveStatus(saveStatus,clearStatus);
                        if(saveStatus == IOStatus.Success) _isModified = false;
                        break;
                    }
                    else
                    {
                        _userInterface.PrintPMError(PMError.SaveWithoutChanges);
                        break;
                    }

                case PMOption.Exit:
                    if(_isModified == false) return;

                    else
                    {
                        _userInterface.PrintPMError(PMError.SaveWithoutChanges);
                        break;
                    }

                case PMOption.Add:
                    RawProduct rawProduct = _userInterface.AskPMAddData();
                    ProductStatus productStatus;
                    AddStatus addStatus;
                    (productStatus, addStatus) = _productService.TryAdd(rawProduct);
                    _userInterface.PrintPMAddStatus(productStatus, addStatus);
                    if(addStatus == AddStatus.Success) _isModified = true;
                    break;

                case PMOption.Help:
                    _userInterface.PrintPMHelp();
                    break;
            }
        }
    }


}
