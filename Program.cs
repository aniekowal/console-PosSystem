namespace posConsole;
using posConsole.CashRegisterNS;
using posConsole.UserInterface;

class Program
{
    static async Task Main()
    {
        var UI = new BasicConsoleUI();
        var CR = new CashRegister("/home/adamniekowal/Projekty/consolePosSystem/console-PosSystem/testDataBase",UI);
        Console.Write(await CR.TryInitializeAsync());
        return;
    }
}