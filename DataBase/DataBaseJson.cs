
namespace posConsole.DataBases;

using posConsole.StaticMethods;
using posConsole.Types;
using System.IO;

abstract class DataBaseJson<T>: DataBase<T> where T: IDataBaseItem<T>
{
    private string _path;

    private string backupPath() => Path.Combine(_path,"backup");
    private string backupJsonPath(string time, int num) => Path.Combine(backupPath(), $"backup-{time}-{num.ToString("D4")}.json");


    public DataBaseJson(string path): base(new List<T>()){
        _path = path;
    }
    
    public async Task<(IOStatus SaveStatus,IOStatus ClearStatus)> TrySaveAsync()
    {
        
        string date = $"{DateTime.Now:yyyy-MM-dd}";
        int nameCounter = 0;
        while (File.Exists(backupJsonPath(date,nameCounter)))
        {
            nameCounter++;
        }

        IOStatus clearCode = IOStatus.NotInit;
        List<T> DatabaseList = new List<T>(GetList());
        HashSet<T> DataBaseHashSet = new HashSet<T>(GetHashSet());
        
        IOStatus JsonDataBaseCode = await JsonMethods.SerializationAsync(Path.Combine(_path,"savetemp.json"), DatabaseList);
        if(JsonDataBaseCode != IOStatus.Success)
        {
            clearCode = IOMethods.TryDelete(Path.Combine(_path,"savetemp.json"));
            return (JsonDataBaseCode,clearCode);
        }

        List<T> TempList;
        IOStatus JsonTempCode;
        (TempList, JsonTempCode) = await JsonMethods.DeserializationAsync<T>(Path.Combine(_path,"savetemp.json"));

        
        if(JsonTempCode != IOStatus.Success)
        {
            clearCode = IOMethods.TryDelete(Path.Combine(_path,"savetemp.json"));
            return (JsonTempCode,clearCode);
        }

        if (!(TempList.Count() == DatabaseList.Count()))
        {
            clearCode = IOMethods.TryDelete(Path.Combine(_path,"savetemp.json"));
            return (IOStatus.InvalidSave,clearCode);
        }
        
        foreach(var item in TempList)
        {
            if(!(DataBaseHashSet.Contains(item)))
            {
                clearCode = IOMethods.TryDelete(Path.Combine(_path,"savetemp.json"));
                return (IOStatus.InvalidSave,clearCode);

            }
        }
       

        IOStatus FileMoveStatus;
        if(File.Exists(Path.Combine(_path, "save.json")))
        {
            FileMoveStatus = IOMethods.TryReplace(Path.Combine(_path,"savetemp.json"),Path.Combine(_path,"save.json"),backupJsonPath(date,nameCounter));
        }
        else
        {
            FileMoveStatus = IOMethods.TryMove(Path.Combine(_path,"savetemp.json"),Path.Combine(_path,"save.json"),true);
        }

        if(FileMoveStatus != IOStatus.Success)
        {
            clearCode = IOMethods.TryDelete(Path.Combine(_path,"savetemp.json"));
            return(FileMoveStatus, clearCode);
        }
        return(IOStatus.Success,IOStatus.Success);

    }


    public async Task<bool> TryLoadAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<bool> TryLoadBackupAsync(string name)
    {
        throw new NotImplementedException();
    }

    public List<string> ListBackups()
    {
        var tempList = new List<string>();
        foreach (string filePath in Directory.GetFiles(Path.Combine(_path, "backup")))
        {
            tempList.Add(Path.GetFileName(filePath));
        }
        return tempList;
    }

}