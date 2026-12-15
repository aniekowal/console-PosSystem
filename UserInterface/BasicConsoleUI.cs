using System.ComponentModel;
using posConsole.Types;

namespace posConsole.UserInterface;


class BasicConsoleUI : IUserInterface
{
    public string AskRecoveryBackupOption(List<string> tab)
    {
        int i = 1;
        foreach(var item in tab)
        {
            Console.WriteLine($"#{i++} --- {item}");
        }
        Console.Write("Opcja: ");
        string? option = Console.ReadLine();
        int choseOption;
        bool successParse = int.TryParse(option,out choseOption);
        if(successParse && choseOption>0 && choseOption<i) return tab[choseOption-1];
        else return "";
    }

    public RecoveryInitOption AskRecoveryOption()
    {
        Console.WriteLine("Wybierz opcje: ");
        Console.WriteLine("1 --- Reload glownego zapisu");
        Console.WriteLine("2 --- Chose backup");
        Console.WriteLine("3 --- Shutdown");
        Console.Write("Opcja: ");
        string? option = Console.ReadLine();
        int choseOption;
        bool successParse = int.TryParse(option,out choseOption);
        if(!successParse)  return RecoveryInitOption.None;
        if(choseOption == 1)                return RecoveryInitOption.Reload;
        else if(choseOption == 2)           return RecoveryInitOption.LoadBackup;
        else if(choseOption == 3)           return RecoveryInitOption.Cancel;
        else                                return RecoveryInitOption.None;
    }

    public void RefreshPage()
    {
        Console.Clear();
    }

    public void PrintInitStatus(IOStatus ProductDBStatus)
    {
        Console.WriteLine("Wynik wczytywania bazy danych");
        Console.WriteLine($"Product Database --- {ProductDBStatus}");

    }

    public void PrintInitSuccess()
    {
        Console.WriteLine("POPRAWNIE WCZYTANO BAZE DANYCH");
    }

    public void PrintRecoveryBackupListStatus(IOStatus status, int count)
    {
        Console.WriteLine($"Listowanie backupow --- {status}");
        Console.WriteLine($"Znaleziono {count} plików backapowych");
    }

    public void PrintRecoveryStatus(RecoveryInitOption option, IOStatus saveStatus = IOStatus.NotInit, string fileName = "")
    {
        if(option== RecoveryInitOption.Reload)              Console.WriteLine($"Zakonczono ponownego wczytania save --- {saveStatus}");
        else if(option == RecoveryInitOption.LoadBackup)    Console.WriteLine($"Pruba wczytania backup [{fileName}] --- {saveStatus}");
        else if(option == RecoveryInitOption.Cancel)        Console.WriteLine($"Zakonczono prube przywracania");
        else                                                Console.WriteLine("Nie wybrano poprawnej opcji");
    }

    public void SetupMenu()
    {
        Console.Clear();
    }

    public ServiceSelector AskMenuOpton()
    {
        Console.WriteLine("Witaj w console-PosSystem");
        Console.WriteLine("Wybierz opcje");
        Console.WriteLine("1. Otwórz nowy rachunek");
        Console.WriteLine("2. Edytuj baze produktów");
        Console.WriteLine("3. Wyłacz system");
        string? option;
        int numOption;
        option = Console.ReadLine();
        if(option == null || !int.TryParse(option, out numOption)) return ServiceSelector.MainMenu;
        switch (numOption)
        {
            case 1:
                return ServiceSelector.SaleOperation;
            case 2:
                return ServiceSelector.ChangeProductDB;
            case 3:
                return ServiceSelector.ShutdownSystem;
            default:
                return ServiceSelector.MainMenu;
        }
    }

    public void PrintNotImplemented(string info)
    {
        Console.Clear();
        Console.WriteLine($"Opcja {info} nie jest dostepna");
        Console.WriteLine("Nacisnij przycisk aby kontynuowac ---");
        Console.ReadKey();
    }

    void IUserInterface.SetupPMMenu()
    {
        Console.Clear();
        Console.WriteLine("Menu modyfikacji Product DataBase");
    }

    PMOption IUserInterface.AskPMOption()
    {
        Console.Write("> ");
        string? option = Console.ReadLine();
        switch (option)
        {
            case "save":
                return PMOption.Save;
            case "exit":
                return PMOption.Exit;
            case "help":
                return PMOption.Help;
            case "add":
                return PMOption.Add;
            default:
                Console.WriteLine("Zla komenda");
                Console.WriteLine("Wpisz help aby wypisac dostepne komendy");
                return PMOption.NotInit;
        }
    }

    void IUserInterface.PrintPMSaveStatus(IOStatus saveStatus, IOStatus clearStatus)
    {
        Console.WriteLine($"Status zapisu --- {saveStatus}");
        if(saveStatus == IOStatus.Success) Console.WriteLine("Zapisz przeszedl pomyslnie");
        else
        {
            Console.WriteLine($"Staus odzysku --- {clearStatus}");
            Console.WriteLine("Zapis nie powiodl sie");
        }
    }

    void IUserInterface.PrintPMError(PMError error)
    {
        switch (error)
        {
            case PMError.ExitWithoutSave:
                Console.WriteLine($"Nie można wyjsc bez zapisu");
                break;
            case PMError.SaveWithoutChanges:
                Console.WriteLine("Nie rozpoczeto zapisu, nie ma zmiany");
                break;
        }
    }

    void IUserInterface.PrintPMHelp()
    {
        Console.WriteLine("save - zapisz plik");
        Console.WriteLine("exit - wyjdz");
        Console.WriteLine("add - dodaj produkt");
    }

    RawProduct IUserInterface.AskPMAddData()
    {
        Console.Write("Nazwa: ");
        string? name = Console.ReadLine();
        Console.Write("EAN: ");
        string? ean = Console.ReadLine();
        Console.Write("Cena: ");
        string? price = Console.ReadLine();
        if (name == null || ean == null || price == null) return new RawProduct("","","");
        else return new RawProduct(ean,name,price);
    }

    public void PrintPMAddStatus(ProductStatus productStatus, AddStatus addStatus)
    {
        Console.WriteLine($"Weryfikacja produktu --- {productStatus}");
        Console.WriteLine($"Dodanie produktu     --- {addStatus}");
        if(addStatus == AddStatus.Success) Console.WriteLine("Produkt został dodany pomyslnie");
        else Console.WriteLine("Produkt nie został dodany");
    }
}
