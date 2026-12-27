namespace PosConsole.App.UserInterface;
using PosConsole.App.Enums;
using PosConsole.Core.Enums;
using PosConsole.Core.Types;

interface IUserInterface
{
    void RefreshPage();
    void PrintNotImplemented(string info);

    void PrintInitStatus(IOStatus ProductDBStatus);
    void PrintInitSuccess();

    RecoveryInitOption AskRecoveryOption();
    void PrintRecoveryStatus(RecoveryInitOption option, IOStatus saveStatus = IOStatus.NotStarted, string fileName = "");
    void PrintRecoveryBackupListStatus(IOStatus status, int count);
    string AskRecoveryBackupOption(List<string> tab);
}
