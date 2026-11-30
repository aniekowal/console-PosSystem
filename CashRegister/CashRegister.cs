namespace posConsole.CashRegister;
using posConsole.DataBases;
using posConsole.StaticMethods;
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

   


    



}