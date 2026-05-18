using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Views.Pages;

public partial class WaiterDesksPage : UserControl
{
    private readonly int? _waiterId;

    public WaiterDesksPage(int? waiterId)
    {
        InitializeComponent();

        _waiterId = waiterId;

        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();

        string search = SearchBox.Text.Trim().ToLower();

        var data =
            from d in db.Desks.AsNoTracking()

            join o in db.Orders.AsNoTracking()
                    .Where(x => x.DateTimeOfClosing == null)
                on d.DeskId equals o.DeskId into orderJoin
            from o in orderJoin.DefaultIfEmpty()

            join w in db.Waiters.AsNoTracking()
                on o.WaiterId equals w.WaiterId into waiterJoin
            from w in waiterJoin.DefaultIfEmpty()

            select new
            {
                d.DeskId,
                d.NumberTable,
                d.Amount,
                d.Status,
                d.Zone,

                OrderId = o != null
                    ? o.OrderId
                    : 0,

                OrderText = o != null
                    ? "Заказ №" + o.OrderId
                    : "Нет заказа",

                WaiterText = w != null
                    ? w.Name
                    : "Не назначен"
            };

        var list = data.ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            list = list
                .Where(x =>
                    (x.NumberTable?.ToString() ?? "").Contains(search) ||
                    (x.Status ?? "").ToLower().Contains(search) ||
                    (x.Zone ?? "").ToLower().Contains(search) ||
                    (x.WaiterText ?? "").ToLower().Contains(search))
                .ToList();
        }

        MainGrid.ItemsSource = list;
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

    private void TakeDesk_Click(object sender, RoutedEventArgs e)
    {
        if (_waiterId == null)
        {
            MessageBox.Show("У пользователя не найден WaiterId");
            return;
        }

        if (MainGrid.SelectedItem == null)
        {
            MessageBox.Show("Выберите столик");
            return;
        }

        dynamic selected = MainGrid.SelectedItem;

        int deskId = selected.DeskId;
        int orderId = selected.OrderId;

        using var db = new AppDbContext();

        var desk = db.Desks.FirstOrDefault(x => x.DeskId == deskId);

        if (desk == null)
        {
            MessageBox.Show("Столик не найден");
            return;
        }

        if (orderId != 0)
        {
            var existingOrder = db.Orders.FirstOrDefault(x => x.OrderId == orderId);

            if (existingOrder == null)
            {
                MessageBox.Show("Заказ не найден");
                return;
            }

            if (existingOrder.WaiterId != null && existingOrder.WaiterId != _waiterId)
            {
                MessageBox.Show("Этот столик уже обслуживает другой официант");
                return;
            }

            existingOrder.WaiterId = _waiterId;
            desk.Status = "Занят";

            db.SaveChanges();

            MessageBox.Show("Вы назначены официантом этого столика");
            LoadData();

            return;
        }

        if (desk.Status != null && desk.Status.ToLower() != "свободен")
        {
            MessageBox.Show("Можно взять только свободный столик");
            return;
        }

        var order = new Order
        {
            DateTimeOfCreation = DateTime.Now,
            DateTimeOfClosing = null,
            CommentToOrder = null,
            DeskId = desk.DeskId,
            StatusOrderId = 1,
            ClientId = null,
            WaiterId = _waiterId
        };

        desk.Status = "Занят";

        db.Orders.Add(order);
        db.SaveChanges();

        MessageBox.Show($"Столик взят. Создан заказ №{order.OrderId}");

        LoadData();
    }
}