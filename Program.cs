namespace posConsole;
using posConsole.Services;
using posConsole.UserInterface;

class Program
{
    static async Task Main()
    {
        var UI = new BasicConsoleUI();
        var CR = new CashRegister("/home/adamniekowal/Projekty/pos-Console/console-PosSystem/testDataBase",UI);
        if (!(await CR.TryInitializeAsync())) return;
        await CR.RunAsync();
        return;
    }
}
