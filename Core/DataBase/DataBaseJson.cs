namespace PosConsole.Core.DataBases;
using PosConsole.Core.Peristance;
using PosConsole.Core.Types;
using PosConsole.Core.Enums;
using System.IO;

abstract public class DataBaseJson<T>: DataBase<T> where T: IDataBaseItem<T>
{
    private string _path;

    private string backupPath() => Path.Combine(_path,"backup");
    private string backupJsonPath(string time, int num) => Path.Combine(backupPath(), backupName(time,num.ToString("D4")));
    private string backupName(string time, string num) => $"backup-{time}-{num}.json";

    protected DataBaseJson(string path): base(new List<T>()){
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

        IOStatus clearCode = IOStatus.NotStarted;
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
            FileMoveStatus = IOMethods.AddDirectory(backupPath());
            if(FileMoveStatus != IOStatus.Success)
            {
                clearCode = IOMethods.TryDelete(Path.Combine(_path,"savetemp.json"));
                return (FileMoveStatus,clearCode);
            }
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
        _isModified = false;
        return(IOStatus.Success,IOStatus.Success);

    }


    public async Task<IOStatus> TryLoadAsync()
    {
        IOStatus Deserializestatus;
        List<T> TempList;
        (TempList, Deserializestatus) = await JsonMethods.DeserializationAsync<T>(Path.Combine(_path, "save.json"));

        if (Deserializestatus != IOStatus.Success)
        {
            return Deserializestatus;
        }
        else
        {
            SetList(TempList);
            return IOStatus.Success;
        }
    }

    public async Task<IOStatus> TryLoadBackupAsync(string name)
    {
        IOStatus Deserializestatus;
        List<T> TempList;
        (TempList, Deserializestatus) = await JsonMethods.DeserializationAsync<T>(Path.Combine(backupPath(), name));

        if (Deserializestatus != IOStatus.Success)
        {
            return Deserializestatus;
        }
        else
        {
            SetList(TempList);
            return IOStatus.Success;
        }
    }

    public (List<string>,IOStatus) ListBackups()
    {
        var tempList = new List<string>();
        try{
            return (Directory.GetFiles(backupPath(),backupName("*","*"))
                    .Select(u => Path.GetFileName(u))
                    .OrderDescending()
                    .ToList(),IOStatus.Success);
        }
        catch(DirectoryNotFoundException)   {return (tempList,IOStatus.DirectoryNotFound);}
        catch(UnauthorizedAccessException)  {return (tempList,IOStatus.AccessDenied);}
        catch(IOException)                  {return (tempList,IOStatus.IoError);}
    }
}
