namespace PosConsole;
using PosConsole.App.Services;
using PosConsole.App.UserInterface;

class Program
{
    static async Task Main()
    {
        var UI = new BasicConsoleUI();
        var CR = new CashRegister("testDataBase",UI);
        if (!(await CR.TryInitializeAsync())) return;
        await CR.RunAsync();
        return;
    }
}
