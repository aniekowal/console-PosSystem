namespace PosConsole.Core.Enums;

enum ProductStatus
{
    Success = 0,
    InvalidParsingPrice,
    InvalidEan,
    InvalidEanControlSum,
    InvalidEanLength,
    InvalidName,
    InvalidPrice
}
