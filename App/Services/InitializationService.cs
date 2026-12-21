namespace PosConsole.App.Services;

using PosConsole.App.Enums;
using PosConsole.Core.DataBases;
using PosConsole.Core.Enums;
using PosConsole.Core.Types;
using PosConsole.App.UserInterface;

class InitializationService
{
    private readonly ProductDataBase _productDB;
    private readonly IUserInterface _userInterface;

    public InitializationService(ProductDataBase productDB, IUserInterface userInterface)
    {
        _productDB = productDB;
        _userInterface = userInterface;
    }

    public async Task<bool> TryInitializeAsync()
    {
        Task<IOStatus> ProductDBTask = _productDB.TryLoadAsync();

        IOStatus ProductDBStatus = await ProductDBTask;

        _userInterface.PrintInitStatus(ProductDBStatus);

        if(ProductDBStatus == IOStatus.Success)
        {
            _userInterface.PrintInitSuccess();
            return true;
        }
        else
        {
            return await TryRecoverInitAsync(_productDB);
        }



    }

    private async Task<bool> TryRecoverInitAsync<T>(DataBaseJson<T> dataBase) where T: IDataBaseItem<T>
    {
        while(true){
            RecoveryInitOption selectedOption = _userInterface.AskRecoveryOption();
            if (selectedOption == RecoveryInitOption.None)
            {
                _userInterface.PrintRecoveryStatus(selectedOption);
            }
            else if(selectedOption == RecoveryInitOption.Reload)
            {
                IOStatus dbStatus = await dataBase.TryLoadAsync();
                _userInterface.PrintRecoveryStatus(selectedOption, dbStatus);
                if(dbStatus == IOStatus.Success) return true;

            }
            else if(selectedOption == RecoveryInitOption.LoadBackup)
            {
                List<string> backupNames;
                IOStatus backupStatus;

                (backupNames,backupStatus) = dataBase.ListBackups();
                int backupTabLength = backupNames.Count();
                _userInterface.PrintRecoveryBackupListStatus(backupStatus, backupTabLength);

                if(backupTabLength!= 0 && backupStatus == IOStatus.Success)
                {
                    string backupName = _userInterface.AskRecoveryBackupOption(backupNames);
                    if(string.IsNullOrEmpty(backupName))
                    {
                        _userInterface.PrintRecoveryStatus(RecoveryInitOption.None);
                    }
                    else
                    {
                        backupStatus = await dataBase.TryLoadBackupAsync(backupName);
                        _userInterface.PrintRecoveryStatus(selectedOption, backupStatus, backupName);
                        if(backupStatus == IOStatus.Success) return true;
                    }
                }
                else
                {
                    _userInterface.PrintRecoveryStatus(RecoveryInitOption.None);
                }

            }
            else if(selectedOption == RecoveryInitOption.Cancel)
            {
                _userInterface.PrintRecoveryStatus(selectedOption);
                return false;
            }

        }
    }
}
