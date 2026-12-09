namespace posConsole.Types;

enum ProductStatus
{
    Success = 0,
    InvalidEan,
    InvalidEanControlSum,
    InvalidEanLength,
    InvalidName,
    InvalidPrice
}