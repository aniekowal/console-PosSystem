using PosConsole.Core.Services;
using PosConsole.Core.DataBases;
using PosConsole.Core.Enums;
using System.Xml.Linq;

namespace PosConsole.Core.Tests;

public class InitServiceTest: IDisposable
{
    private readonly string _path = Directory.CreateTempSubdirectory().FullName;
    private readonly InitService _initService;

    public InitServiceTest()
    {
        _initService = new InitService(new  ProductDataBase(_path));
    }

    public void Dispose() => Directory.Delete(_path, recursive: true);

    [Fact]
    public async Task TryInitAsync_NoSaveFile_ReturnsFileNotFound()
    {
        IOStatus status = await _initService.TryInitAsync();

        Assert.Equal(IOStatus.FileNotFound, status);
    }

    [Fact]
    public async Task TryInitAsync_FileWithBlankBrackets_ReturnsSucess()
    {
        File.WriteAllText(Path.Combine(_path, "save.json"), "[]");
        IOStatus status = await _initService.TryInitAsync();

        Assert.Equal(IOStatus.Success, status);
    }

    [Fact]
    public async Task TryInitAsync_FileWithInvalidText_ReturnsInvalidJson()
    {
        File.WriteAllText(Path.Combine(_path,"save.json"), "abc");
        IOStatus status = await _initService.TryInitAsync();

        Assert.Equal(IOStatus.InvalidJson, status);
    }

    [Fact]
    public async Task TryListBackups_WithoutDirectory_ReturnsDirectoryNotFound()
    {
        IOStatus status;
        List<string> list;
        (list,status) = _initService.TryListBackups();

        Assert.Equal(IOStatus.DirectoryNotFound, status);
    }

    [Fact]
    public async Task TryListBackups_TwoExistingBackups_ReturnsSuccess()
    {
        Directory.CreateDirectory(Path.Combine(_path, "backup"));
        File.WriteAllText(Path.Combine(_path,"backup","backup-2026-01-01-0000.json"),"[]");
        File.WriteAllText(Path.Combine(_path,"backup","backup-2026-01-01-0001.json"),"[]");
        File.WriteAllText(Path.Combine(_path,"backup","other.json"),[]);

        IOStatus status;
        List<string> list;
        (list,status) = _initService.TryListBackups();

        List<string> expected = ["backup-2026-01-01-0001.json", "backup-2026-01-01-0000.json"];

        Assert.Equal(IOStatus.Success, status);
        Assert.Equal(expected, list);
    }

    [Fact]
    public async Task TryInitBackupAsync_LoadExistingBackup_ReturnsSuccess()
    {
        Directory.CreateDirectory(Path.Combine(_path, "backup"));
        File.WriteAllText(Path.Combine(_path,"backup","backup-2026-01-01-0000.json"),"[]");

        IOStatus status;
        List<string> list;
        (list,status) = _initService.TryListBackups();

        IOStatus initStatus = await _initService.TryInitBackupAsync(list[0]);

        Assert.Equal(IOStatus.Success, status);
        Assert.Equal(IOStatus.Success, initStatus);
    }

    [Fact]
    public async Task TryInitBackupAsync_LoadNotExistingBackup_ReturnsSuccess()
    {
        Directory.CreateDirectory(Path.Combine(_path, "backup"));


        IOStatus initStatus = await _initService.TryInitBackupAsync("backup-2026-01-01-0000.json");

        Assert.Equal(IOStatus.FileNotFound, initStatus);
    }

}
