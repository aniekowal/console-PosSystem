namespace posConsole.UserInterface;
using posConsole.Types;

interface IUserInterface
{
    void Clear();

    void PrintInitStatus(IOStatus ProductDBStatus);
    void PrintInitSuccess();
    
    RecoveryInitOption AskRecoveryOption();
    void PrintRecoveryStatus(RecoveryInitOption option, string fileName = "", IOStatus saveStatus=IOStatus.NotInit);
    void PrintRecoveryBackupListStatus(IOStatus status, int count);
    string AskRecoveryBackupOption(List<string> tab);



}