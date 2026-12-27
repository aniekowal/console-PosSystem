namespace PosConsole.Core.Services;

using PosConsole.Core.DataBases;
using PosConsole.Core.Enums;

public class InitService
{
    private readonly ProductDataBase _productDB;

    public InitService(ProductDataBase productDB)
    {
        _productDB = productDB;
    }

    public async Task<IOStatus> TryInitAsync()
    {
        Task<IOStatus> ProductDBTask = _productDB.TryLoadAsync();

        IOStatus ProductDBStatus = await ProductDBTask;

        return ProductDBStatus;
    }

    public Task<IOStatus> TryInitBackupAsync(string backupName) => _productDB.TryLoadBackupAsync(backupName);

    public (List<string>, IOStatus) TryListBackups() => _productDB.ListBackups();

}
