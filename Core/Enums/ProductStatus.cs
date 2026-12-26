namespace PosConsole.Core.Enums;

public enum ProductStatus
{
    Success = 0,
    InvalidParsingPrice,
    InvalidEan,
    InvalidEanControlSum,
    InvalidEanLength,
    InvalidName,
    InvalidPrice
}
