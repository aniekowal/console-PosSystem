namespace posConsole.Types;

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
