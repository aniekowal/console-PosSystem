using PosConsole.App.Enums;
using PosConsole.Core.Enums;
using PosConsole.Core.Services;
using Spectre.Console;

namespace PosConsole.App.Screens;

internal class InitScreen
{
    private readonly InitService _initService;

    public InitScreen(InitService initService)
    {
        _initService = initService;
    }

    public async Task<bool> RunAsync()
    {
        IOStatus ProductDBStatus = await _initService.TryInitAsync();
        List<RecoveryInitOption> RecoveryOptions = new List<RecoveryInitOption>{RecoveryInitOption.Reload,RecoveryInitOption.LoadBackup,RecoveryInitOption.Cancel};
        BasicSpectreMethods.WriteStatus(ProductDBStatus,IOStatus.Success, "Status wczytania bazy produktow");

        while (true)
        {
            if(ProductDBStatus != IOStatus.Success)
            {

                RecoveryInitOption option = BasicSpectreMethods.PromptOptions(RecoveryOptions, RecoveryOptionToString, "Wybierz obcje odzyskiwania bazy produktow");
                if(option == RecoveryInitOption.Reload)
                {
                    ProductDBStatus = await _initService.TryInitAsync();
                    BasicSpectreMethods.WriteStatus(ProductDBStatus,IOStatus.Success, "Status reloadu bazy produktow");
                }
                else if(option == RecoveryInitOption.LoadBackup)
                {
                    List<string> backupList;
                    IOStatus backupListStatus;
                    (backupList, backupListStatus) = _initService.TryListBackups();
                    BasicSpectreMethods.WriteStatus(backupListStatus,IOStatus.Success, "Status listowania backupow bazy produktow");
                    int countBackups = backupList.Count();
                    if(backupListStatus != IOStatus.Success)
                    {
                        AnsiConsole.MarkupLine("Brak mozliwosci wylistowania backupow");
                        continue;
                    }
                    else if(countBackups == 0)
                    {
                        AnsiConsole.MarkupLine("Nie znaleziono backupow");
                        continue;
                    }
                    else
                    {
                        string backupFile = BasicSpectreMethods.PromptOptions(backupList, x => x, "Wybierz save do odzysku");
                        ProductDBStatus = await _initService.TryInitBackupAsync(backupFile);
                        BasicSpectreMethods.WriteStatus(ProductDBStatus,IOStatus.Success, "Status załadowania backupu bazy produktow");
                    }
                }
                else if(option == RecoveryInitOption.Cancel)
                {
                    return false;
                }
            }
            else
            {
                AnsiConsole.MarkupLine("Baza prokutków została wczytania poprawnie");
                AnsiConsole.MarkupLine("Wcisnij dowolny przycisk aby kontynułowac");
                Console.ReadKey();
                return true;
            }

        }


    }

    private string RecoveryOptionToString(RecoveryInitOption option)
    {
        if(option == RecoveryInitOption.Reload) return "Reload pliku zapisu";
        else if(option == RecoveryInitOption.LoadBackup) return "Zaladuj plik zapisu";
        else if(option == RecoveryInitOption.Cancel) return "Zakoncz odzyskliwanie";
        else throw new ArgumentOutOfRangeException();
    }
}
