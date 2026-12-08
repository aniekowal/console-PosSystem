namespace posConsole.CashRegisterNS;
using posConsole.DataBases;
using posConsole.Types;
using posConsole.UserInterface;

sealed class CashRegister
{
    private ProductDataBase _productDB;
    private IUserInterface _userInterface;
    public CashRegister(string productDBPath, IUserInterface userInterface)
    {
        _productDB = new ProductDataBase(productDBPath);
        _userInterface = userInterface;
    }

    public async Task<bool> TryInitializeAsync()
    {
        Task<IOStatus> ProductDBTask = _productDB.TryLoadAsync();
        
        IOStatus ProductDBStatus = await ProductDBTask;

        _userInterface.PrintInitStatus(ProductDBStatus);

        if(ProductDBStatus == IOStatus.Success)
        {
            _userInterface.PrintInitSuccess();
            return true;
        }
        else
        {
            return await TryRecoverInitAsync(_productDB);
        }
        
 

    }

    private async Task<bool> TryRecoverInitAsync<T>(DataBaseJson<T> dataBase) where T: IDataBaseItem<T>
    {
        while(true){
            RecoveryInitOption selectedOption = _userInterface.AskRecoveryOption();
            if (selectedOption == RecoveryInitOption.None)
            {
                _userInterface.PrintRecoveryStatus(selectedOption);
            }
            else if(selectedOption == RecoveryInitOption.Reload)
            {
                IOStatus dbStatus = await dataBase.TryLoadAsync();
                _userInterface.PrintRecoveryStatus(selectedOption, dbStatus);
                if(dbStatus == IOStatus.Success) return true;
                
            }
            else if(selectedOption == RecoveryInitOption.LoadBackup)
            {
                List<string> backupNames;
                IOStatus backupStatus;
                
                (backupNames,backupStatus) = dataBase.ListBackups();
                int backupTabLength = backupNames.Count();
                _userInterface.PrintRecoveryBackupListStatus(backupStatus, backupTabLength);

                if(backupTabLength!= 0 && backupStatus == IOStatus.Success)
                {
                    string backupName = _userInterface.AskRecoveryBackupOption(backupNames);
                    if(string.IsNullOrEmpty(backupName))
                    {
                        _userInterface.PrintRecoveryStatus(RecoveryInitOption.None);
                    }
                    else
                    {
                        backupStatus = await dataBase.TryLoadBackupAsync(backupName);
                        _userInterface.PrintRecoveryStatus(selectedOption, backupStatus, backupName);
                        if(backupStatus == IOStatus.Success) return true;
                    }
                }
                else
                {
                    _userInterface.PrintRecoveryStatus(RecoveryInitOption.None);
                }

            }
            else if(selectedOption == RecoveryInitOption.Cancel)
            {
                _userInterface.PrintRecoveryStatus(selectedOption);
                return false;
            }

        }
    }

    public (ProductStatus,AddStatus) TryAdd(string name, decimal price, long ean)
    {
        ProductStatus productStatus = Product.ValidateData(name,price,ean);
        if(productStatus != ProductStatus.Success) return (productStatus,AddStatus.NotStarted);

        AddStatus addStatus = _productDB.TryAdd(new Product(name,price,ean));
        return (productStatus,addStatus);

    }

    public DeleteStatus TryDelete(Product item) => _productDB.TryDelete(item);
    

    public Product? SearchByEan(long ean) => _productDB.Where(Product.MatchesEan(ean)).FirstOrDefault();
    public List<Product> SearchByName(string name) => _productDB.Where(Product.MatchesName(name));
}