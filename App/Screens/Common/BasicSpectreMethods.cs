namespace PosConsole.App.Screens;

using Spectre.Console;

static internal class BasicSpectreMethods
{
    static public void WriteStatus<T>(T statusEnum, T successEnum, string message) where T: struct, Enum
    {
        if(statusEnum.Equals(successEnum))
        {
            AnsiConsole.MarkupLine($"{Markup.Escape(message)} --- [green]OK[/]");
        }
        else
        {
            AnsiConsole.MarkupLine($"{Markup.Escape(message)} --- [red]{statusEnum}[/]");
        }
    }

    static public T PromptOptions<T>(List<T> options, Func<T,string> converter, string title="") where T: notnull
    {
        T option = AnsiConsole.Prompt<T>(new SelectionPrompt<T>()
            .Title(title)
            .AddChoices(options)
            .UseConverter(converter));
        return option;
    }
}
