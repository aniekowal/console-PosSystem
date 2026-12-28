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
        BasicSpectreMethods.WriteStatus(ProductDBStatus,IOStatus.Success, "Product database load status");

        while (true)
        {
            if(ProductDBStatus != IOStatus.Success)
            {

                RecoveryInitOption option = BasicSpectreMethods.PromptOptions(RecoveryOptions, RecoveryOptionToString, "Choose a product database recovery option");
                if(option == RecoveryInitOption.Reload)
                {
                    ProductDBStatus = await _initService.TryInitAsync();
                    BasicSpectreMethods.WriteStatus(ProductDBStatus,IOStatus.Success, "Product database reload status");
                }
                else if(option == RecoveryInitOption.LoadBackup)
                {
                    List<string> backupList;
                    IOStatus backupListStatus;
                    (backupList, backupListStatus) = _initService.TryListBackups();
                    BasicSpectreMethods.WriteStatus(backupListStatus,IOStatus.Success, "Product database backup listing status");
                    int countBackups = backupList.Count();
                    if(backupListStatus != IOStatus.Success)
                    {
                        AnsiConsole.MarkupLine("Could not list backups");
                        continue;
                    }
                    else if(countBackups == 0)
                    {
                        AnsiConsole.MarkupLine("No backups found");
                        continue;
                    }
                    else
                    {
                        string backupFile = BasicSpectreMethods.PromptOptions(backupList, x => x, "Choose a backup to restore");
                        ProductDBStatus = await _initService.TryInitBackupAsync(backupFile);
                        BasicSpectreMethods.WriteStatus(ProductDBStatus,IOStatus.Success, "Product database backup load status");
                    }
                }
                else if(option == RecoveryInitOption.Cancel)
                {
                    return false;
                }
            }
            else
            {
                AnsiConsole.MarkupLine("Product database loaded successfully");
                AnsiConsole.MarkupLine("Press any key to continue");
                Console.ReadKey();
                return true;
            }

        }


    }

    private string RecoveryOptionToString(RecoveryInitOption option)
    {
        if(option == RecoveryInitOption.Reload) return "Reload save file";
        else if(option == RecoveryInitOption.LoadBackup) return "Load a backup";
        else if(option == RecoveryInitOption.Cancel) return "Cancel recovery";
        else throw new ArgumentOutOfRangeException();
    }
}
