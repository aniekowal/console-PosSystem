namespace posConsole.CashRegister;
using posConsole.DataBases;
using posConsole.Types;
using posConsole.UserInterface;

class CashRegister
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
        throw new NotImplementedException();
    }


    



}