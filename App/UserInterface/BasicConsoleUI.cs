namespace PosConsole.App.UserInterface;

using PosConsole.App.Enums;
using PosConsole.Core.Enums;
using PosConsole.Core.Types;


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
            case "edit":
                return PMOption.Edit;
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
            case PMError.InvalidPriceFormat:
                Console.WriteLine("Zly format kwoty");
                break;
            case PMError.ProductNotFound:
                Console.WriteLine("Produkt nie został znaleziony");
                break;
            case PMError.ToMuchItemFound:
                Console.WriteLine("Znaleziono za duzo produktow, zmniejsz kryteria");
                break;
            case PMError.InvalidField:
                Console.WriteLine("Podane dane sa w zlym formacie");
                break;
        }
    }

    void IUserInterface.PrintPMHelp()
    {
        Console.WriteLine("save - zapisz plik");
        Console.WriteLine("exit - wyjdz");
        Console.WriteLine("add - dodaj produkt");
        Console.WriteLine("edit - edytuj dany produkt");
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

    PMEditSearchOption IUserInterface.AskPMSearchOption()
    {
        Console.Write("Czy chesz szukac wiele elementow? [T/N]");
        string? option = Console.ReadLine();
        if(option != null && option.Equals("T", StringComparison.CurrentCultureIgnoreCase)) return PMEditSearchOption.SearchName;
        else if(option != null && option.Equals("N", StringComparison.CurrentCultureIgnoreCase)) return PMEditSearchOption.SearchEan;
        else return PMEditSearchOption.NotSelected;
    }

    string? IUserInterface.AskEan()
    {
        Console.Write("Podaj EAN: ");
        return Console.ReadLine();
    }

    string? IUserInterface.AskName()
    {
        Console.Write("Podaj nazwe: ");
        return Console.ReadLine();
    }

    string? IUserInterface.AskPrice()
    {
        Console.Write("Podaj cene: ");
        return Console.ReadLine();
    }

    Product? IUserInterface.ChoseProduct(List<Product> tab)
    {
        int counter = 0;
        foreach(Product item in tab)
        {
            Console.WriteLine($"#{counter++} --- {item.Name} - {item.Ean}");
        }
        Console.Write("Wybiesz element: ");
        string? strOption = Console.ReadLine();
        int option;
        if(!int.TryParse(strOption, out option) || option < 0 || option > counter-1)
        {
            return null;
        }
        else return tab[option];


    }

    PMEditOption IUserInterface.AskPMEditOption()
    {
        Console.Write("[EDIT]> ");
        string? option = Console.ReadLine();
        switch (option)
        {
            case "discard":
                return PMEditOption.Discard;
            case "help":
                return PMEditOption.Help;
            case "diff":
                return PMEditOption.Diff;
            case "change ean":
                return PMEditOption.ChangeEan;
            case "change name":
                return PMEditOption.ChangeName;
            case "change price":
                return PMEditOption.ChangePrice;
            case "replace":
                return PMEditOption.Replace;
            case "delete":
                return PMEditOption.Delete;
            default:
                Console.WriteLine("Zla komenda");
                Console.WriteLine("Wpisz help aby wypisac dostepne komendy");
                return PMEditOption.NotInit;
        }
    }

    void IUserInterface.PrintPMEditHelp()
    {
        Console.WriteLine("discard - porzuc edycje");
        Console.WriteLine("diff - pokarz zmiane");
        Console.WriteLine("chagne [ean/name/price] - zmiana danego pola");
        Console.WriteLine("replace - zmien stary product na nowy");
    }

    void IUserInterface.PrintPMEditDiff(Product oldProduct, RawProduct rawProduct)
    {
        Console.WriteLine($"Name: {oldProduct.Name} -> {rawProduct.Name}");
        Console.WriteLine($"Ean:  {oldProduct.Ean} -> {rawProduct.Ean}");
        Console.WriteLine($"Price:{oldProduct.Price} -> {rawProduct.Price}");
    }

    void IUserInterface.PrintPMReplaceStatus(ProductStatus productStatus, ReplaceStatus replaceStatus)
    {
        Console.WriteLine($"Weryfikacja produktu --- {productStatus}");
        Console.WriteLine($"Zmiana produktu     --- {replaceStatus}");
        if(replaceStatus == ReplaceStatus.Success) Console.WriteLine("Produkt został zmieniony pomyslnie");
        else Console.WriteLine("Produkt nie został zmieniony");
    }


    void IUserInterface.PrintPMDeleteStatus(DeleteStatus deleteStatus)
    {
        Console.WriteLine($"Usuwanie produktu --- {deleteStatus}");
        if(deleteStatus == DeleteStatus.Success) Console.WriteLine("Produkt został usuniety");
        else Console.WriteLine("Produkt nie został usuniety");
    }
}
