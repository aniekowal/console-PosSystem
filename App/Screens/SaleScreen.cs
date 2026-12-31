using System.Reflection.Metadata;
using PosConsole.Core.Services;
using PosConsole.Core.Types;
using PosConsole.Core.Enums;
using Spectre.Console;
using PosConsole.App.Enums;

namespace PosConsole.App.Screens;

sealed internal class SaleScreen
{
    private const int MaxQuantityDigits = 3;
    private SaleService _saleService;
    private string _inputText;
    private string _message;
    private int _selectedOption;
    private int _quantity = 1;
    private string[] _options = {"Delete","Change Quantity","New Cart","Exit Sale","Finish","Cancel"};
    private SaleScreenSelector _saleScreenSelector;
    internal SaleScreen(SaleService saleService)
    {
        _saleService = saleService;
        _message = "";
        _inputText = "";
        _saleScreenSelector = SaleScreenSelector.Scan;
    }

    internal void Run()
    {
        while(true)
        {
            Draw(_saleService.ReturnReadOnlyList());
            var key = Console.ReadKey();
            bool exit = false;
            switch(_saleScreenSelector)
            {
                case SaleScreenSelector.Scan:
                    exit = HandleScan(key);
                    break;
                case SaleScreenSelector.Option:
                    exit = HandleOption(key);
                    break;
                case SaleScreenSelector.Delete:
                    HandleDeletion(key);
                    break;
                case SaleScreenSelector.ChangeQuantity:
                    HandleChangeQuantity(key);
                    break;
            }
            if(exit) return;
        }
    }

    // Handle... methods return true when the sale screen should be closed
    private bool HandleScan(ConsoleKeyInfo key)
    {
        if(char.IsAsciiDigit(key.KeyChar))
        {
            _inputText += key.KeyChar;
        }
        else if(key.Key == ConsoleKey.Backspace){
            if(string.IsNullOrEmpty(_inputText)) return false;
            _inputText = _inputText[..^1];
        }
        else if(key.Key == ConsoleKey.Enter)
        {
            SaleStatus saleStatus = _saleService.TryAdd(_inputText, _quantity);

            if(saleStatus == SaleStatus.Success) _message = "Product Added";
            if(saleStatus == SaleStatus.ItemNotFound) _message = $"Product not found my ean {_inputText}";
            _inputText = "";
            _quantity = 1;
        }
        else if(key.KeyChar == '*')
        {
            // quantity for the next product: 5 * EAN Enter
            if(_inputText.Length <= MaxQuantityDigits && int.TryParse(_inputText, out int quantity) && quantity > 0)
            {
                _quantity = quantity;
            }
            else _message = "Invalid quantity";
            _inputText = "";
        }
        else if(key.Key == ConsoleKey.Escape)
        {
            _inputText = "";
            _quantity = 1;
            _saleService.NewCart();
            return true;
        }
        else if(key.Key == ConsoleKey.O)
        {
            _selectedOption = 0;
            _quantity = 1;
            _saleScreenSelector = SaleScreenSelector.Option;
        }
        return false;
    }

    private bool HandleOption(ConsoleKeyInfo key)
    {
        switch(key.Key)
        {
            case ConsoleKey.DownArrow :
                _selectedOption = (_selectedOption+1) % _options.Count();
                break;
            case ConsoleKey.UpArrow:
                _selectedOption = (_selectedOption-1+_options.Count()) % _options.Count();
                break;
            case ConsoleKey.Escape:
                _saleScreenSelector = SaleScreenSelector.Scan;
                break;
            case ConsoleKey.Enter:
                switch (_options[_selectedOption])
                {
                    case "Cancel":
                        _saleScreenSelector = SaleScreenSelector.Scan;
                        break;
                    case "Exit Sale":
                        _saleScreenSelector = SaleScreenSelector.Scan;
                        _saleService.NewCart();
                        return true;
                    case "New Cart":
                        _saleService.NewCart();
                        _saleScreenSelector = SaleScreenSelector.Scan;
                        break;
                    case "Finish":
                        if(!_saleService.ReturnReadOnlyList().Any())
                        {
                            _message="Cart is empty\nFinish cant be done";
                            _saleScreenSelector = SaleScreenSelector.Scan;
                            break;
                        }
                        else
                        {
                            _message=$"Sold\nTotal cost: {_saleService.GetSum()}";
                            _saleService.NewCart();
                            _saleScreenSelector = SaleScreenSelector.Scan;
                            break;
                        }
                    case "Delete":
                        if(!_saleService.ReturnReadOnlyList().Any())
                        {
                            _message="Cart is empty\nDelete method cant be done";
                            _saleScreenSelector = SaleScreenSelector.Scan;
                            break;
                        }
                        else
                        {
                            _saleScreenSelector = SaleScreenSelector.Delete;
                            break;
                        }
                    case "Change Quantity":
                        if(!_saleService.ReturnReadOnlyList().Any())
                        {
                            _message="Cart is empty\nUnavaible to chagne quantity";
                            _saleScreenSelector = SaleScreenSelector.Scan;
                            break;
                        }
                        else
                        {
                            _selectedOption = 0;
                            _inputText = "";
                            _message = "";
                            _saleScreenSelector = SaleScreenSelector.ChangeQuantity;
                            break;
                        }
                }
                break;
            default:
                break;

        }
        return false;
    }

    private void HandleDeletion(ConsoleKeyInfo key)
    {
        int length = _saleService.ReturnReadOnlyList().Count();
        switch(key.Key)
        {
            case ConsoleKey.DownArrow :
                _selectedOption = (_selectedOption+1) % length;
                break;
            case ConsoleKey.UpArrow:
                _selectedOption = (_selectedOption-1+length) % length;
                break;
            case ConsoleKey.Escape:
                _saleScreenSelector = SaleScreenSelector.Scan;
                break;
            case ConsoleKey.Enter:
                _saleService.Delete(_saleService.ReturnReadOnlyList()[_selectedOption]);
                length--;
                if(length == 0) _saleScreenSelector = SaleScreenSelector.Scan;
                else if(_selectedOption >= length) _selectedOption = length - 1;
                break;
        }
    }


    private void HandleChangeQuantity(ConsoleKeyInfo key)
    {
        IReadOnlyList<CartItem> cartItems = _saleService.ReturnReadOnlyList();
        if(char.IsAsciiDigit(key.KeyChar))
        {
            if(_inputText.Length < MaxQuantityDigits) _inputText += key.KeyChar;
            return;
        }
        switch(key.Key)
        {
            case ConsoleKey.DownArrow:
                _selectedOption = (_selectedOption+1) % cartItems.Count;
                break;
            case ConsoleKey.UpArrow:
                _selectedOption = (_selectedOption-1+cartItems.Count) % cartItems.Count;
                break;
            case ConsoleKey.Backspace:
                if(_inputText.Length > 0) _inputText = _inputText[..^1];
                break;
            case ConsoleKey.Escape:
                _inputText = "";
                _saleScreenSelector = SaleScreenSelector.Scan;
                break;
            case ConsoleKey.Enter:
                if(int.TryParse(_inputText, out int quantity)
                    && _saleService.TryChangeQuantity(cartItems[_selectedOption], quantity) == SaleStatus.Success)
                {
                    _message = "Quantity changed";
                }
                else _message = "Invalid quantity";
                _inputText = "";
                break;
        }
    }

    internal void Draw(IReadOnlyList<CartItem> cartItems)
    {
        Console.Clear();
        var screen = new Layout("Root").SplitColumns(
            new Layout("Left").Ratio(2),
            new Layout("Right").Ratio(1)
        );

        var cartItemTable = new Table()
            .Border(TableBorder.Simple)
            .BorderColor(Color.Grey)
            .Expand()
            .AddColumn("Name")
            .AddColumn("Price")
            .AddColumn("Quantity");


        if (!cartItems.Any())
        {
            screen["Left"].Update( new Panel(
                Align.Center(
                new Markup("[grey]Sale not started[/]"),
                VerticalAlignment.Middle))
                .Expand());
        }
        else
        {
            screen["Left"].SplitRows(
                new Layout("CartItemTab"),
                new Layout("Sum").Size(3)
            );

            bool isSelecting = _saleScreenSelector == SaleScreenSelector.Delete
                || _saleScreenSelector == SaleScreenSelector.ChangeQuantity;

            // 3 - sum panel, 2 - cart panel frame, 3 - table header
            int visibleRows = Math.Max(1, Console.WindowHeight - 3 - 2 - 3);
            int firstRow = Math.Max(0, cartItems.Count - visibleRows);
            if (isSelecting && _selectedOption < firstRow) firstRow = _selectedOption;
            int lastRow = Math.Min(cartItems.Count, firstRow + visibleRows);

            // a wrapped name would take two lines, so long names are cut
            // the cart has 2/3 of the width, 34 - frames, padding and the other columns
            int maxNameLength = Math.Max(10, Console.WindowWidth * 2 / 3 - 34);

            for (int i = firstRow; i < lastRow; i++)
            {
                string name = cartItems[i].Product.Name;
                if (name.Length > maxNameLength) name = name[..(maxNameLength - 3)] + "...";
                name = Markup.Escape(name);
                string price = cartItems[i].Product.Price.ToString("F2");
                string quantity = cartItems[i].Quantity.ToString();

                if (isSelecting && i == _selectedOption)
                    cartItemTable.AddRow($"[invert]> {name}[/]", $"[invert]{price}[/]", $"[invert]{quantity}[/]");
                else
                    cartItemTable.AddRow(name, price, quantity);
            }
            screen["Left"]["CartItemTab"].Update(new Panel(cartItemTable).Header("Cart").Expand());

            var sumGrid = new Grid()
                .Expand()
                .AddColumn()
                .AddColumn(new GridColumn().RightAligned())
                .AddRow("SUM", _saleService.GetSum().ToString("F2"));

            screen["Left"]["Sum"].Update(new Panel(sumGrid).Expand());

        }


        switch(_saleScreenSelector){
            case SaleScreenSelector.Scan:
                screen["Right"].SplitRows(
                    new Layout("Ean Reader").Size(3),
                    new Layout("Last Action")
                );
                string prefix = _quantity > 1 ? $"{_quantity} x " : "EAN: ";
                screen["Ean Reader"].Update(new Panel(new Markup($"{prefix}{_inputText}")).Expand());
                screen["Last Action"].Update(new Panel(new Markup($"{Markup.Escape(_message)}")).Expand());
                break;
            case SaleScreenSelector.Option:
                string lines = "";
                for (int i = 0; i < _options.Length; i++)
                {
                    string name = Markup.Escape(_options[i]);
                    lines += i == _selectedOption ? $"[invert]> {name}[/]\n" : $"  {name}\n";
                }
                screen["Right"].Update(new Panel(new Markup(lines)).Header("Options").Expand());
                break;
            case SaleScreenSelector.Delete:
                screen["Right"].Update(new Panel(new Markup("Enter - delete\nEsc - back")).Header("Delete").Expand());
                break;
            case SaleScreenSelector.ChangeQuantity:
                screen["Right"].SplitRows(
                    new Layout("New Quantity").Size(3),
                    new Layout("Change Info")
                );
                screen["New Quantity"].Update(new Panel(new Markup($"Quantity: {_inputText}")).Expand());
                screen["Change Info"].Update(new Panel(new Markup($"Enter - change\nEsc - back\n\n{Markup.Escape(_message)}")).Header("Change quantity").Expand());
                break;
        }
        AnsiConsole.Write(screen);

    }




}
