namespace posConsole.UserInterface;
using posConsole.Types;

interface IUserInterface
{
    void ClearConsole();

    void PrintInitStatus(IOStatus ProductDBStatus);
    void PrintInitSuccess();


}