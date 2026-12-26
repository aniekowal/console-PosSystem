using System.Reflection.Metadata.Ecma335;

namespace PosConsole.Core.DataBases;
using System.Collections.ObjectModel;
using PosConsole.Core.Types;
using PosConsole.Core.Enums;

abstract public class DataBase<T> where T: IDataBaseItem<T>
{
    private List<T> _dataBaseList;
    private HashSet<T> _dataBaseHS;
    protected bool _isModified;

    public bool IsModified() => _isModified;

    public DataBase(List<T> dbList)
    {
        _dataBaseList = new List<T>(dbList);
        _dataBaseHS = new HashSet<T>(dbList);
        _isModified = false;
    }

    protected ReadOnlyCollection<T> GetList()
    {
        return _dataBaseList.AsReadOnly();
    }

    protected ReadOnlySet<T> GetHashSet()
    {
        return _dataBaseHS.AsReadOnly();
    }

    protected void SetList(List<T> list)
    {
        _dataBaseList = new List<T>(list);
        _dataBaseHS = new HashSet<T>(list);
    }

    public virtual AddStatus TryAdd(T item)
    {
        if(!this.IsAny(item))
        {
            _dataBaseHS.Add(item);
            _dataBaseList.Add(item);
            _isModified = true;
            return AddStatus.Success;
        }
        else return AddStatus.ExistingElement;
    }

    public virtual DeleteStatus TryDelete(T item)
    {
        if(IsAny(item))
        {
            _dataBaseHS.Remove(item);
            _dataBaseList.Remove(item);
            _isModified = true;
            return DeleteStatus.Success;
        }
        else return DeleteStatus.NotFound;
    }

    public bool IsAny(T item)
    {
        return _dataBaseHS.Contains(item);
    }

    public List<T> Where(Func<T,bool> comparator)
    {
        var ValueList = new List<T>();
        foreach(var item in _dataBaseList)
        {
            if (comparator(item)) ValueList.Add(item);
        }
        return ValueList;
    }




}
