using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;

namespace RestaurantDbPractica.Views.Pages;

public partial class WaiterOrdersPage : UserControl
{
    private readonly int? _waiterId;

    public WaiterOrdersPage(int? waiterId)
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

        var orders =
            from o in db.Orders.AsNoTracking()
            where o.WaiterId == _waiterId

            join c in db.Clients.AsNoTracking()
                on o.ClientId equals c.ClientId into clientJoin
            from c in clientJoin.DefaultIfEmpty()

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

                ClientName = c != null
                    ? (c.FullName ?? c.Name ?? "Клиент не указан")
                    : "Клиент не указан",

                DeskNumber = d != null && d.NumberTable != null
                    ? d.NumberTable.ToString()
                    : "-",

                OrderStatus = o.DateTimeOfClosing == null
                    ? (st != null ? (st.Title ?? "Без статуса") : "Без статуса")
                    : "Закрыт"
            };

        var list = orders
            .ToList()
            .Select(o =>
            {
                var payment = db.Payments
                    .AsNoTracking()
                    .Where(p => p.OrderId == o.OrderId)
                    .OrderByDescending(p => p.PaymentId)
                    .FirstOrDefault();

                decimal total = payment?.TotalAmount ?? CalculateOrderTotal(o.OrderId);

                return new
                {
                    o.OrderId,

                    DateText = o.DateTimeOfCreation?.ToString("dd.MM.yyyy HH:mm") ?? "",

                    o.ClientName,

                    o.DeskNumber,

                    o.OrderStatus,

                    PaymentStatus = payment != null
                        ? payment.PaymentStatus
                        : "Нет заявки",

                    PaymentMethod = payment != null
                        ? payment.PaymentMethod
                        : "-",

                    PaymentId = payment?.PaymentId,

                    Total = total,

                    TotalText = $"{total.ToString("0.00", CultureInfo.InvariantCulture)} ₽",

                    o.CommentToOrder,

                    IsClosed = o.DateTimeOfClosing != null
                };
            })
            .OrderByDescending(x => x.OrderId)
            .ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            list = list
                .Where(x =>
                    x.OrderId.ToString().Contains(search) ||
                    x.ClientName.ToLower().Contains(search) ||
                    x.DeskNumber.ToLower().Contains(search) ||
                    x.OrderStatus.ToLower().Contains(search) ||
                    x.PaymentStatus.ToLower().Contains(search))
                .ToList();
        }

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

    private void AcceptPayment_Click(object sender, RoutedEventArgs e)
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

        var payment = db.Payments
            .Where(p => p.OrderId == order.OrderId)
            .OrderByDescending(p => p.PaymentId)
            .FirstOrDefault();

        if (payment == null)
        {
            MessageBox.Show("Клиент ещё не отправил заявку на оплату");
            return;
        }

        if (payment.PaymentStatus == "Оплачено")
        {
            MessageBox.Show("Оплата уже принята");
            return;
        }

        if (payment.PaymentStatus != "Ожидает подтверждения")
        {
            MessageBox.Show("Нет активной заявки на оплату");
            return;
        }

        decimal total = payment.TotalAmount ?? CalculateOrderTotal(order.OrderId);

        if (total <= 0)
        {
            MessageBox.Show("Нельзя принять оплату. Сумма заказа равна 0.");
            return;
        }

        payment.PaymentStatus = "Оплачено";
        payment.DateTime = DateTime.Now;
        payment.TotalAmount = total;

        order.DateTimeOfClosing = DateTime.Now;
        order.StatusOrderId = 3; // 3 = Выполнен

        var desk = db.Desks.FirstOrDefault(x => x.DeskId == order.DeskId);

        if (desk != null)
            desk.Status = "Свободен";

        db.SaveChanges();

        MessageBox.Show(
            $"Оплата принята\n\n" +
            $"Способ: {payment.PaymentMethod}\n" +
            $"Сумма: {total:0.00} ₽"
        );

        LoadData();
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