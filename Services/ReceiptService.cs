using System;
using System.IO;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RestaurantDbPractica.Data;

namespace RestaurantDbPractica.Services;

public static class ReceiptService
{
    public static void CreateReceipt(int paymentId)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        using var db = new AppDbContext();

        var payment = db.Payments.FirstOrDefault(x => x.PaymentId == paymentId);

        if (payment == null)
            throw new Exception("Платёж не найден");

        var order = db.Orders.FirstOrDefault(x => x.OrderId == payment.OrderId);

        if (order == null)
            throw new Exception("Заказ не найден");

        var client = db.Clients.FirstOrDefault(x => x.ClientId == order.ClientId);

        var waiter = db.Waiters.FirstOrDefault(x => x.WaiterId == order.WaiterId);

        var desk = db.Desks.FirstOrDefault(x => x.DeskId == order.DeskId);

        var orderItems = db.OrderCompositions
            .Where(x => x.OrderId == order.OrderId)
            .ToList();

        var menuItems = db.Menus.ToList();

        decimal total = payment.TotalAmount ?? 0;

        if (total <= 0)
        {
            total = orderItems.Sum(item =>
            {
                var menu = menuItems.FirstOrDefault(x => x.MenuId == item.MenuId);

                decimal price = menu?.Price ?? 0;
                int amount = item.Amount ?? 0;

                return price * amount;
            });
        }

        string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

        string filePath = Path.Combine(
            desktop,
            $"Receipt_Payment_{payment.PaymentId}.pdf"
        );

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);

                page.DefaultTextStyle(x => x.FontSize(13));

                page.Header()
                    .Column(header =>
                    {
                        header.Item()
                            .Text("RestaurantDB")
                            .FontSize(26)
                            .Bold()
                            .FontColor(Colors.Green.Darken2);

                        header.Item()
                            .Text("Кассовый чек")
                            .FontSize(16)
                            .FontColor(Colors.Grey.Darken2);
                    });

                page.Content().Column(column =>
                {
                    column.Spacing(10);

                    column.Item()
                        .Text($"Чек №{payment.PaymentId}")
                        .FontSize(20)
                        .Bold();

                    column.Item().Text($"Заказ №{order.OrderId}");

                    column.Item().Text(
                        $"Дата создания заказа: {(order.DateTimeOfCreation.HasValue ? order.DateTimeOfCreation.Value.ToString("dd.MM.yyyy HH:mm") : "Не указана")}"
                    );

                    column.Item().Text(
                        $"Дата оплаты: {(payment.DateTime.HasValue ? payment.DateTime.Value.ToString("dd.MM.yyyy HH:mm") : "Не указана")}"
                    );

                    column.Item().Text($"Клиент: {client?.FullName ?? client?.Name ?? "Не указан"}");

                    column.Item().Text($"Официант: {waiter?.Name ?? "Не указан"}");

                    column.Item().Text($"Столик: {(desk?.NumberTable != null ? desk.NumberTable.ToString() : "Не указан")}");

                    column.Item().Text($"Способ оплаты: {payment.PaymentMethod ?? "Не указан"}");

                    column.Item().Text($"Статус оплаты: {payment.PaymentStatus ?? "Не указан"}");

                    column.Item().LineHorizontal(1);

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Блюдо").Bold();
                            header.Cell().Text("Кол-во").Bold();
                            header.Cell().Text("Цена").Bold();
                            header.Cell().Text("Сумма").Bold();
                        });

                        foreach (var item in orderItems)
                        {
                            var menu = menuItems.FirstOrDefault(x => x.MenuId == item.MenuId);

                            decimal price = menu?.Price ?? 0;
                            int amount = item.Amount ?? 0;
                            decimal sum = price * amount;

                            table.Cell().Text(menu?.Title ?? "Блюдо удалено");
                            table.Cell().Text(amount.ToString());
                            table.Cell().Text($"{price:0.00} ₽");
                            table.Cell().Text($"{sum:0.00} ₽");
                        }
                    });

                    column.Item().LineHorizontal(1);

                    column.Item()
                        .AlignRight()
                        .Text($"Итого: {total:0.00} ₽")
                        .FontSize(20)
                        .Bold();

                    column.Item()
                        .Text("Спасибо за посещение!")
                        .FontSize(16)
                        .Italic();
                });

                page.Footer()
                    .AlignCenter()
                    .Text("Сформировано в RestaurantDB");
            });
        }).GeneratePdf(filePath);

        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = filePath,
            UseShellExecute = true
        });
    }
}