namespace PosConsole.App.Screens;

using PosConsole.App.Enums;
using PosConsole.App.Services;
using Spectre.Console;

class MainMenuScreen
{
    private readonly SaleScreen _saleScreen;
    private readonly ProductMenuScreen _productMenuScreen;

    public MainMenuScreen(SaleScreen saleScreen, ProductMenuScreen productMenuService)
    {
        _saleScreen = saleScreen;
        _productMenuScreen = productMenuService;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            Console.Clear();
            AnsiConsole.Write(new FigletText("CONSOLE POS").Color(Color.DarkViolet));
            var option = AnsiConsole.Prompt<MainMenuSelector>(new SelectionPrompt<MainMenuSelector>()
                .Title("Choose an option")
                .AddChoices(MainMenuSelector.NewCard, MainMenuSelector.ProductDB, MainMenuSelector.Quit)
                .UseConverter(e => MainMenuSelectorToString(e)));

            switch (option)
            {
                case MainMenuSelector.NewCard:
                    _saleScreen.Run();
                    break;
                case MainMenuSelector.ProductDB:
                    await _productMenuScreen.RunAsync();
                    break;
                case MainMenuSelector.Quit:
                    return;
            }

        }
    }

    string MainMenuSelectorToString(MainMenuSelector mainMenuSelector)
    {
        switch (mainMenuSelector)
        {
            case MainMenuSelector.NewCard:
                return "New sale";
            case MainMenuSelector.ProductDB:
                return "Edit product database";
            case MainMenuSelector.Quit:
                return "Quit";
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
