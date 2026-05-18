using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;

namespace RestaurantDbPractica.Views.Pages;

public partial class ExcelReportPage : UserControl
{
    public ExcelReportPage()
    {
        InitializeComponent();

        FromDate.SelectedDate = DateTime.Today.AddMonths(-1);
        ToDate.SelectedDate = DateTime.Today;
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        if (FromDate.SelectedDate == null || ToDate.SelectedDate == null)
        {
            MessageBox.Show("Выберите даты");
            return;
        }

        var from = FromDate.SelectedDate.Value.Date;
        var to = ToDate.SelectedDate.Value.Date.AddDays(1).AddTicks(-1);

        using var db = new AppDbContext();

        var orders = db.Orders
            .AsNoTracking()
            .Where(o => o.DateTimeOfCreation >= from && o.DateTimeOfCreation <= to)
            .OrderBy(o => o.DateTimeOfCreation)
            .ToList();

        var clients = db.Clients.AsNoTracking().ToList();
        var waiters = db.Waiters.AsNoTracking().ToList();
        var desks = db.Desks.AsNoTracking().ToList();
        var statuses = db.StatusOrders.AsNoTracking().ToList();
        var payments = db.Payments.AsNoTracking().ToList();
        var compositions = db.OrderCompositions.AsNoTracking().ToList();
        var menus = db.Menus.AsNoTracking().ToList();

        var path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            $"RestaurantDB_Orders_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
        );

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Заказы");

        ws.Cell(1, 1).Value = "Отчёт по заказам RestaurantDB";
        ws.Range(1, 1, 1, 12).Merge();

        ws.Cell(2, 1).Value = $"Период: {from:dd.MM.yyyy} - {to:dd.MM.yyyy}";
        ws.Range(2, 1, 2, 12).Merge();

        ws.Cell(4, 1).Value = "№ заказа";
        ws.Cell(4, 2).Value = "Дата создания";
        ws.Cell(4, 3).Value = "Дата закрытия";
        ws.Cell(4, 4).Value = "Клиент";
        ws.Cell(4, 5).Value = "Телефон";
        ws.Cell(4, 6).Value = "Столик";
        ws.Cell(4, 7).Value = "Официант";
        ws.Cell(4, 8).Value = "Статус заказа";
        ws.Cell(4, 9).Value = "Что заказывали";
        ws.Cell(4, 10).Value = "Способ оплаты";
        ws.Cell(4, 11).Value = "Статус оплаты";
        ws.Cell(4, 12).Value = "Сумма";

        int row = 5;
        decimal totalRevenue = 0;

        foreach (var order in orders)
        {
            var client = clients.FirstOrDefault(x => x.ClientId == order.ClientId);
            var waiter = waiters.FirstOrDefault(x => x.WaiterId == order.WaiterId);
            var desk = desks.FirstOrDefault(x => x.DeskId == order.DeskId);
            var status = statuses.FirstOrDefault(x => x.StatusOrderId == order.StatusOrderId);

            var payment = payments
                .Where(x => x.OrderId == order.OrderId)
                .OrderByDescending(x => x.PaymentId)
                .FirstOrDefault();

            var orderItems = compositions
                .Where(x => x.OrderId == order.OrderId)
                .ToList();

            string dishesText = string.Join(Environment.NewLine, orderItems.Select(item =>
            {
                var menu = menus.FirstOrDefault(x => x.MenuId == item.MenuId);

                string dishName = menu?.Title ?? "Блюдо удалено";
                int amount = item.Amount ?? 0;
                decimal price = menu?.Price ?? 0;
                decimal sum = price * amount;

                if (!string.IsNullOrWhiteSpace(item.CommentToDish))
                {
                    return $"{dishName} x{amount} = {sum:0.00} ₽ ({item.CommentToDish})";
                }

                return $"{dishName} x{amount} = {sum:0.00} ₽";
            }));

            decimal orderTotal = orderItems.Sum(item =>
            {
                var menu = menus.FirstOrDefault(x => x.MenuId == item.MenuId);

                decimal price = menu?.Price ?? 0;
                int amount = item.Amount ?? 0;

                return price * amount;
            });

            totalRevenue += orderTotal;

            ws.Cell(row, 1).Value = order.OrderId;

            ws.Cell(row, 2).Value = order.DateTimeOfCreation;
            ws.Cell(row, 2).Style.DateFormat.Format = "dd.MM.yyyy HH:mm";

            if (order.DateTimeOfClosing != null)
            {
                ws.Cell(row, 3).Value = order.DateTimeOfClosing;
                ws.Cell(row, 3).Style.DateFormat.Format = "dd.MM.yyyy HH:mm";
            }
            else
            {
                ws.Cell(row, 3).Value = "Не закрыт";
            }

            ws.Cell(row, 4).Value = client?.FullName ?? client?.Name ?? "Не указан";
            ws.Cell(row, 5).Value = client?.Phone ?? client?.Number ?? "Не указан";
            ws.Cell(row, 6).Value = desk?.NumberTable != null ? $"Столик {desk.NumberTable}" : "Не указан";
            ws.Cell(row, 7).Value = waiter?.Name ?? "Не указан";
            ws.Cell(row, 8).Value = status?.Title ?? "Без статуса";
            ws.Cell(row, 9).Value = string.IsNullOrWhiteSpace(dishesText) ? "Нет блюд" : dishesText;
            ws.Cell(row, 10).Value = payment?.PaymentMethod ?? "Не оплачено";
            ws.Cell(row, 11).Value = payment?.PaymentStatus ?? "Нет оплаты";
            ws.Cell(row, 12).Value = orderTotal;
            ws.Cell(row, 12).Style.NumberFormat.Format = "#,##0.00 ₽";

            row++;
        }

        int totalRow = row + 1;

        ws.Cell(totalRow, 11).Value = "Итого:";
        ws.Cell(totalRow, 12).Value = totalRevenue;
        ws.Cell(totalRow, 12).Style.NumberFormat.Format = "#,##0.00 ₽";

        var titleRange = ws.Range(1, 1, 1, 12);
        titleRange.Style.Font.Bold = true;
        titleRange.Style.Font.FontSize = 16;
        titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        titleRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#B5D5CA");

        var periodRange = ws.Range(2, 1, 2, 12);
        periodRange.Style.Font.Italic = true;
        periodRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        periodRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFFCD6");

        var headerRange = ws.Range(4, 1, 4, 12);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#B5D5CA");
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        var tableRange = ws.Range(4, 1, Math.Max(4, row - 1), 12);
        tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        tableRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        for (int i = 5; i < row; i++)
        {
            if (i % 2 == 0)
            {
                ws.Range(i, 1, i, 12).Style.Fill.BackgroundColor = XLColor.FromHtml("#D1EEFC");
            }
            else
            {
                ws.Range(i, 1, i, 12).Style.Fill.BackgroundColor = XLColor.White;
            }

            ws.Cell(i, 9).Style.Alignment.WrapText = true;
        }

        var totalRange = ws.Range(totalRow, 11, totalRow, 12);
        totalRange.Style.Font.Bold = true;
        totalRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#E0A9AF");
        totalRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        totalRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        ws.Columns().AdjustToContents();

        ws.Column(1).Width = 12;
        ws.Column(2).Width = 18;
        ws.Column(3).Width = 18;
        ws.Column(4).Width = 28;
        ws.Column(5).Width = 18;
        ws.Column(6).Width = 14;
        ws.Column(7).Width = 24;
        ws.Column(8).Width = 18;
        ws.Column(9).Width = 45;
        ws.Column(10).Width = 18;
        ws.Column(11).Width = 18;
        ws.Column(12).Width = 16;

        ws.Column(9).Style.Alignment.WrapText = true;

        ws.SheetView.FreezeRows(4);

        wb.SaveAs(path);

        MessageBox.Show($"Отчёт создан:\n{path}");
    }
}