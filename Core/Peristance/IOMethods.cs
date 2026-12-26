namespace PosConsole.Core.Peristance;

using System;
using System.IO;
using PosConsole.Core.Enums;

static internal class IOMethods
{
    public static IOStatus TryDelete(string file)
    {
        try {File.Delete(file);}
        catch(UnauthorizedAccessException)     {return IOStatus.AccessDenied; }
        catch(DirectoryNotFoundException)       {return IOStatus.DirectoryNotFound; }
        catch(IOException)                      {return IOStatus.IoError; }
        return IOStatus.Success;
    }

    public static IOStatus TryMove(string from, string to, bool overwrite)
    {
        try {File.Move(from,to,overwrite); return IOStatus.Success; }
        catch(UnauthorizedAccessException) {return IOStatus.AccessDenied;}
        catch(DirectoryNotFoundException)  {return IOStatus.DirectoryNotFound;}
        catch(FileNotFoundException) {return  IOStatus.FileNotFound;}
        catch(IOException){return IOStatus.IoError;}
    }

    public static IOStatus TryReplace(string from, string to, string backup)
    {
        try{File.Replace(from, to, backup); return IOStatus.Success;}
        catch(UnauthorizedAccessException) {return IOStatus.AccessDenied;}
        catch(DirectoryNotFoundException)  {return IOStatus.DirectoryNotFound;}
        catch(FileNotFoundException) {return  IOStatus.FileNotFound;}
        catch(IOException){return IOStatus.IoError;}

    }

    public static IOStatus AddDirectory(string dir)
    {
        try{Directory.CreateDirectory(dir); return IOStatus.Success;}
        catch(UnauthorizedAccessException) {return IOStatus.AccessDenied;}
        catch(DirectoryNotFoundException)  {return IOStatus.DirectoryNotFound;}
        catch(IOException){return IOStatus.IoError;}

    }
}
