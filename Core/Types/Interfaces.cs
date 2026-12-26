namespace PosConsole.Core.Types;
public interface IDataBaseItem<T>: IEquatable<T> where T: IDataBaseItem<T>
{
}
