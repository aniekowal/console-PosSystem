namespace posConsole.UserInterface;
using posConsole.Types;

interface IUserInterface
{
    void RefreshPage();
    void PrintNotImplemented(string info);

    void PrintInitStatus(IOStatus ProductDBStatus);
    void PrintInitSuccess();

    RecoveryInitOption AskRecoveryOption();
    void PrintRecoveryStatus(RecoveryInitOption option, IOStatus saveStatus = IOStatus.NotInit, string fileName = "");
    void PrintRecoveryBackupListStatus(IOStatus status, int count);
    string AskRecoveryBackupOption(List<string> tab);

    void SetupMenu();
    ServiceSelector AskMenuOpton();


    void SetupPMMenu();
    PMOption AskPMOption();
    void PrintPMSaveStatus(IOStatus saveStatus, IOStatus clearStatus);
    void PrintPMError(PMError error);
    void PrintPMHelp();
    RawProduct AskPMAddData();

    void PrintPMAddStatus(ProductStatus productStatus, AddStatus addStatus);




}
