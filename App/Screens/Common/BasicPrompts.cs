namespace PosConsole.App.Screens;

static class BasicPrompts
{
    public static string? AskField(string fieldName)
    {
        Console.Write($"{fieldName}: ");
        return Console.ReadLine();
    }

    public static bool AskBool(string message)
    {
        Console.WriteLine(message);
        string? option = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(option))
        {
            return false;
        }
        else if(option.Equals("tak", StringComparison.OrdinalIgnoreCase) || option.Equals("t", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        else return false;
    }
}
