namespace PosConsole.Core.Enums;


public enum IOStatus
{
    NotStarted = 0,
    Success = 1,
    FileNotFound,
    DirectoryNotFound,
    AccessDenied,
    IoError,
    InvalidJson,
    NullList,
    InvalidSave,
    InvalidHash,

}
