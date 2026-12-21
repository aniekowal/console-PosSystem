namespace PosConsole.App.Services;

using PosConsole.Core.Services;
using PosConsole.Core.Enums;
using PosConsole.Core.Types;
using PosConsole.App.Enums;
using PosConsole.App.UserInterface;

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
                        _userInterface.PrintPMError(PMError.ExitWithoutSave);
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
                case PMOption.Edit:
                    if(EditProduct()) _isModified = true;
                    break;


            }
        }
    }

    private bool EditProduct()
    {
        PMEditSearchOption pmEditSearchOption = _userInterface.AskPMSearchOption();
        Product? product;
        RawProduct rawProduct;
        if(pmEditSearchOption == PMEditSearchOption.SearchEan)
        {
            string? ean = _userInterface.AskEan();
            if(string.IsNullOrWhiteSpace(ean))
            {
                _userInterface.PrintPMError(PMError.InvalidField);
                return false;
            }
            product = _productService.SearchByEan(ean.Trim());
            if(product == null)
            {
                _userInterface.PrintPMError(PMError.ProductNotFound);
                return false;
            }
        }
        else if(pmEditSearchOption == PMEditSearchOption.SearchName)
        {
            string? name = _userInterface.AskName();
            if(string.IsNullOrWhiteSpace(name))
            {
                _userInterface.PrintPMError(PMError.InvalidField);
                return false;
            }
            List<Product> tabProduct = _productService.SearchByName(name);
            int tabLenght = tabProduct.Count();
            if (tabLenght == 0)
            {
                _userInterface.PrintPMError(PMError.ProductNotFound);
                return false;
            }
            else if(tabLenght == 1)
            {
                product = tabProduct.First();

            }
            else if(tabLenght > 10)
            {
                _userInterface.PrintPMError(PMError.ToMuchItemFound);
                return false;
            }
            else
            {
                product = _userInterface.ChoseProduct(tabProduct);
                if(product == null)
                {
                    _userInterface.PrintPMError(PMError.InvalidField);
                    return false;
                }

            }
        }
        else
        {
            _userInterface.PrintPMError(PMError.InvalidField);
            return false;
        }

        rawProduct = new RawProduct(product.Ean, product.Name, product.Price.ToString());

        while (true)
        {
            PMEditOption pmEditOption= _userInterface.AskPMEditOption();
            switch (pmEditOption)
            {
                case PMEditOption.Discard:
                    return false;
                case PMEditOption.NotInit:
                    break;
                case PMEditOption.Help:
                    _userInterface.PrintPMEditHelp();
                    break;
                case PMEditOption.Diff:
                   _userInterface.PrintPMEditDiff(product, rawProduct);
                   break;
                case PMEditOption.ChangeEan:
                    string? ean = _userInterface.AskEan();
                    if (string.IsNullOrWhiteSpace(ean))
                    {
                        _userInterface.PrintPMError(PMError.InvalidField);
                    }
                    else
                    {
                        rawProduct = new RawProduct(ean.Trim(), rawProduct.Name, rawProduct.Price);
                    }
                    break;
                case PMEditOption.ChangeName:
                    string? name = _userInterface.AskName();
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        _userInterface.PrintPMError(PMError.InvalidField);
                    }
                    else
                    {
                        rawProduct = new RawProduct(rawProduct.Ean, name.Trim(), rawProduct.Price);
                    }
                    break;
                case PMEditOption.ChangePrice:
                    string? price = _userInterface.AskPrice();
                    if (string.IsNullOrWhiteSpace(price))
                    {
                        _userInterface.PrintPMError(PMError.InvalidField);
                    }
                    else
                    {
                        rawProduct = new RawProduct(rawProduct.Ean, rawProduct.Name, price.Trim());
                    }
                    break;
                case PMEditOption.Replace:
                    ProductStatus productStatus;
                    ReplaceStatus replaceStatus;
                    (productStatus, replaceStatus) = _productService.TryReplace(product, rawProduct);
                    _userInterface.PrintPMReplaceStatus(productStatus, replaceStatus);
                    if(replaceStatus == ReplaceStatus.Success)
                    {
                        return true;
                    }
                    else
                    {
                        break;
                    }
                case PMEditOption.Delete:
                    DeleteStatus deleteStatus = _productService.TryDelete(product);
                    _userInterface.PrintPMDeleteStatus(deleteStatus);
                    if(deleteStatus == DeleteStatus.Success)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }




            }

        }
    }


}
