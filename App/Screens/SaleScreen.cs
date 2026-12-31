using System.Reflection.Metadata;
using PosConsole.Core.Services;
using PosConsole.Core.Types;
using Spectre.Console;

namespace PosConsole.App.Screens;

sealed internal class SaleScreen
{
    private SaleService _saleService;
    internal SaleScreen(SaleService saleService)
    {
        _saleService = saleService;
    }

    internal void Run()
    {
        Draw(_saleService.ReturnReadOnlyList());
        Console.ReadKey();
    }

    internal void Draw(IReadOnlyList<CartItem> cartItems)
    {
        var screen = new Layout("Root").SplitColumns(
            new Layout("Left"),
            new Layout("Right")
        );

        var cartItemTable = new Table()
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

        }

        AnsiConsole.Write(screen);

    }




}
