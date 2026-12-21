namespace PosConsole.Core.Types;
interface IDataBaseItem<T>: IEquatable<T> where T: IDataBaseItem<T>
{
}
