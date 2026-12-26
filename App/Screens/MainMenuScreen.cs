namespace PosConsole.App.Screens;

using PosConsole.App.Enums;
using PosConsole.App.Services;
using Spectre.Console;

class MainMenuScreen
{
    private readonly SaleService _saleService;
    private readonly ProductMenuScreen _productMenuScreen;

    public MainMenuScreen(SaleService saleService, ProductMenuScreen productMenuService)
    {
        _saleService = saleService;
        _productMenuScreen = productMenuService;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            Console.Clear();
            AnsiConsole.Write(new FigletText("CONSOLE POS").Color(Color.DarkViolet));
            var option = AnsiConsole.Prompt<MainMenuSelector>(new SelectionPrompt<MainMenuSelector>()
                .Title("Wybierz opcje")
                .AddChoices(MainMenuSelector.NewCard, MainMenuSelector.ProductDB, MainMenuSelector.Quit)
                .UseConverter(e => MainMenuSelectorToString(e)));

            switch (option)
            {
                case MainMenuSelector.NewCard:
                    _saleService.Run();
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
                return "Nowy rachunek";
            case MainMenuSelector.ProductDB:
                return "Edycja bazy produktów";
            case MainMenuSelector.Quit:
                return "Wyłacz system";
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
