using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Views.Pages;

public partial class ClientOrdersPage : UserControl
{
    private readonly int? _clientId;

    public ClientOrdersPage(int? clientId)
    {
        InitializeComponent();

        _clientId = clientId;

        LoadData();
    }

    private void LoadData()
    {
        if (_clientId == null)
        {
            MessageBox.Show("У клиента не найден ClientId");
            return;
        }

        using var db = new AppDbContext();

        var orders =
            from o in db.Orders.AsNoTracking()
            where o.ClientId == _clientId

            join d in db.Desks.AsNoTracking()
                on o.DeskId equals d.DeskId into deskJoin
            from d in deskJoin.DefaultIfEmpty()

            join st in db.StatusOrders.AsNoTracking()
                on o.StatusOrderId equals st.StatusOrderId into statusJoin
            from st in statusJoin.DefaultIfEmpty()

            select new
            {
                o.OrderId,
                o.DateTimeOfCreation,
                o.DateTimeOfClosing,
                o.CommentToOrder,

                DeskText = d != null && d.NumberTable != null
                    ? d.NumberTable.ToString()
                    : "-",

                OrderStatus = st != null
                    ? (st.Title ?? "Без статуса")
                    : "Без статуса"
            };

        var list = orders
            .ToList()
            .Select(o =>
            {
                decimal total = CalculateOrderTotal(o.OrderId);

                var payment = db.Payments
                    .AsNoTracking()
                    .Where(p => p.OrderId == o.OrderId)
                    .OrderByDescending(p => p.PaymentId)
                    .FirstOrDefault();

                return new
                {
                    o.OrderId,

                    DateText = o.DateTimeOfCreation?.ToString("dd.MM.yyyy HH:mm") ?? "",

                    o.DeskText,

                    OrderStatus = o.DateTimeOfClosing == null
                        ? o.OrderStatus
                        : "Закрыт",

                    PaymentStatus = payment != null
                        ? payment.PaymentStatus
                        : "Не отправлена",

                    PaymentMethod = payment != null
                        ? payment.PaymentMethod
                        : "-",

                    Total = total,

                    TotalText = $"{total.ToString("0.00", CultureInfo.InvariantCulture)} ₽",

                    o.CommentToOrder,

                    IsClosed = o.DateTimeOfClosing != null
                };
            })
            .OrderByDescending(x => x.OrderId)
            .ToList();

        MainGrid.ItemsSource = list;
    }

    private decimal CalculateOrderTotal(int orderId)
    {
        using var db = new AppDbContext();

        var data =
            from oc in db.OrderCompositions.AsNoTracking()
            where oc.OrderId == orderId

            join m in db.Menus.AsNoTracking()
                on oc.MenuId equals m.MenuId

            select new
            {
                Amount = oc.Amount ?? 0,
                Price = m.Price ?? 0
            };

        return data
            .ToList()
            .Sum(x => x.Amount * x.Price);
    }

    private void SendPaymentRequest_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem == null)
        {
            MessageBox.Show("Выберите заказ");
            return;
        }

        dynamic selected = MainGrid.SelectedItem;

        int orderId = selected.OrderId;

        using var db = new AppDbContext();

        var order = db.Orders.FirstOrDefault(x => x.OrderId == orderId);

        if (order == null)
        {
            MessageBox.Show("Заказ не найден");
            return;
        }

        if (order.DateTimeOfClosing != null)
        {
            MessageBox.Show("Этот заказ уже закрыт");
            return;
        }

        decimal total = CalculateOrderTotal(order.OrderId);

        if (total <= 0)
        {
            MessageBox.Show("Нельзя отправить оплату. В заказе нет блюд.");
            return;
        }

        bool hasWaitingPayment = db.Payments.Any(p =>
            p.OrderId == order.OrderId &&
            p.PaymentStatus == "Ожидает подтверждения");

        if (hasWaitingPayment)
        {
            MessageBox.Show("Заявка на оплату уже отправлена официанту");
            return;
        }

        bool hasPaidPayment = db.Payments.Any(p =>
            p.OrderId == order.OrderId &&
            p.PaymentStatus == "Оплачено");

        if (hasPaidPayment)
        {
            MessageBox.Show("Этот заказ уже оплачен");
            return;
        }

        string method = ((ComboBoxItem)PaymentMethodBox.SelectedItem)
            .Content
            .ToString()!;

        var payment = new Payment
        {
            OrderId = order.OrderId,
            DateTime = DateTime.Now,
            PaymentMethod = method,
            PaymentStatus = "Ожидает подтверждения",
            TotalAmount = total
        };

        order.StatusOrderId = 5;

        db.Payments.Add(payment);
        db.SaveChanges();

        MessageBox.Show(
            $"Заявка на оплату отправлена официанту\n\n" +
            $"Способ оплаты: {method}\n" +
            $"Сумма: {total:0.00} ₽"
        );

        LoadData();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        LoadData();
    }
}