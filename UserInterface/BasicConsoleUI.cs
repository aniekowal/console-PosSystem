using posConsole.Types;

namespace posConsole.UserInterface;


class BasicConsoleUI : IUserInterface
{
    public string AskRecoveryBackupOption(List<string> tab)
    {
        throw new NotImplementedException();
    }

    public RecoveryInitOption AskRecoveryOption()
    {
        throw new NotImplementedException();
    }

    public void Clear()
    {
        throw new NotImplementedException();
    }

    public void PrintInitStatus(IOStatus ProductDBStatus)
    {
        throw new NotImplementedException();
    }

    public void PrintInitSuccess()
    {
        throw new NotImplementedException();
    }

    public void PrintRecoveryBackupListStatus(IOStatus status, int count)
    {
        throw new NotImplementedException();
    }

    public void PrintRecoveryStatus(RecoveryInitOption option, string fileName = "", IOStatus saveStatus = IOStatus.NotInit)
    {
        throw new NotImplementedException();
    }
}