using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Services;

namespace RestaurantDbPractica.Views.Pages;

public partial class WaiterPaymentsPage : UserControl
{
    private readonly int? _waiterId;

    public WaiterPaymentsPage(int? waiterId)
    {
        InitializeComponent();

        _waiterId = waiterId;

        LoadData();
    }

    private void LoadData()
    {
        if (_waiterId == null)
        {
            MessageBox.Show("У пользователя не найден WaiterId");
            return;
        }

        using var db = new AppDbContext();

        string search = SearchBox.Text.Trim().ToLower();

        var data =
            from p in db.Payments.AsNoTracking()

            join o in db.Orders.AsNoTracking()
                on p.OrderId equals o.OrderId

            where o.WaiterId == _waiterId

            join d in db.Desks.AsNoTracking()
                on o.DeskId equals d.DeskId into deskJoin
            from d in deskJoin.DefaultIfEmpty()

            select new
            {
                p.PaymentId,

                OrderText = "Заказ №" + p.OrderId,

                DateText = p.DateTime != null
                    ? p.DateTime.Value.ToString("dd.MM.yyyy HH:mm")
                    : "",

                PaymentMethod = p.PaymentMethod ?? "",

                PaymentStatus = p.PaymentStatus ?? "",

                Total = p.TotalAmount ?? 0,

                DeskText = d != null && d.NumberTable != null
                    ? "Столик " + d.NumberTable
                    : "Столик не указан"
            };

        var list = data
            .ToList()
            .Select(x => new
            {
                x.PaymentId,
                x.OrderText,
                x.DateText,
                x.PaymentMethod,
                x.PaymentStatus,
                TotalText = $"{x.Total.ToString("0.00", CultureInfo.InvariantCulture)} ₽",
                x.DeskText
            })
            .ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            list = list
                .Where(x =>
                    x.OrderText.ToLower().Contains(search) ||
                    x.PaymentMethod.ToLower().Contains(search) ||
                    x.PaymentStatus.ToLower().Contains(search) ||
                    x.DeskText.ToLower().Contains(search))
                .ToList();
        }

        MainGrid.ItemsSource = list;
    }

    private void Receipt_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem == null)
        {
            MessageBox.Show("Выберите оплату");
            return;
        }

        dynamic selected = MainGrid.SelectedItem;

        int paymentId = selected.PaymentId;

        try
        {
            ReceiptService.CreateReceipt(paymentId);
            MessageBox.Show("Чек создан");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Ошибка создания чека:\n\n" +
                ex.Message + "\n\n" +
                "InnerException:\n" +
                ex.InnerException?.Message
            );
        }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        LoadData();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        LoadData();
    }
}