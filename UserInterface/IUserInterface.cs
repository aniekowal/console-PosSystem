namespace posConsole.UserInterface;
using posConsole.Types;

interface IUserInterface
{
    void ClearConsole();

    void PrintLoadStatus(IOStatus ProductDBStatus);
}