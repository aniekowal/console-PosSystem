using System.Reflection.Metadata;
using PosConsole.Core.Services;
using PosConsole.Core.Types;
using PosConsole.Core.Enums;
using Spectre.Console;

namespace PosConsole.App.Screens;

sealed internal class SaleScreen
{
    private SaleService _saleService;
    private string _inputText;
    private string _message;
    internal SaleScreen(SaleService saleService)
    {
        _saleService = saleService;
        _message = "";
        _inputText = "";
    }

    internal void Run()
    {
        while(true)
        {
            Draw(_saleService.ReturnReadOnlyList());
            var key = Console.ReadKey();
            if(char.IsAsciiDigit(key.KeyChar)) _inputText += key.KeyChar;
            else if(key.Key == ConsoleKey.Backspace){
                if(string.IsNullOrEmpty(_inputText)) continue;
                _inputText = _inputText[..^1];
            }
            else if(key.Key == ConsoleKey.Enter)
            {
                SaleStatus saleStatus = _saleService.TryAdd(_inputText);

                if(saleStatus == SaleStatus.Success) _message = "Product Added";
                if(saleStatus == SaleStatus.ItemNotFound) _message = $"Product not found my ean {_inputText}";
                _inputText = "";
            }
            else if(key.Key == ConsoleKey.Escape)
            {
                _inputText = "";
                _saleService.NewCart();
                return;
            }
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

            foreach(var item in cartItems)
            {
                cartItemTable.AddRow(Markup.Escape(item.Product.Name), item.Product.Price.ToString("F2"), item.Quantity.ToString());
            }
            screen["Left"]["CartItemTab"].Update(new Panel(cartItemTable).Header("Cart").Expand());

            var sumGrid = new Grid()
                .Expand()
                .AddColumn()
                .AddColumn(new GridColumn().RightAligned())
                .AddRow("SUM", _saleService.GetSum().ToString("F2"));

            screen["Left"]["Sum"].Update(new Panel(sumGrid).Expand());

        }

        screen["Right"].Update(new Panel(new Markup($"EAN: {_inputText}\n{_message}")).Expand());

        AnsiConsole.Write(screen);

    }




}
