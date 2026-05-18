using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Views.Pages;

public partial class ClientDesksPage : UserControl
{
    private readonly int? _clientId;

    public ClientDesksPage(int? clientId)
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

        string search = SearchBox.Text.Trim().ToLower();

        var data =
            from d in db.Desks.AsNoTracking()

            join o in db.Orders.AsNoTracking()
                    .Where(x => x.DateTimeOfClosing == null)
                on d.DeskId equals o.DeskId into orderJoin
            from o in orderJoin.DefaultIfEmpty()

            join c in db.Clients.AsNoTracking()
                on o.ClientId equals c.ClientId into clientJoin
            from c in clientJoin.DefaultIfEmpty()

            select new
            {
                d.DeskId,
                d.NumberTable,
                d.Amount,
                d.Status,
                d.Zone,

                OrderId = o != null ? o.OrderId : 0,

                ReservedClientId = o != null ? o.ClientId : null,

                ReservedClientName = c != null
                    ? (c.FullName ?? c.Name ?? "Клиент без имени")
                    : "-",

                ReservationText = o != null
                    ? "Заказ/бронь №" + o.OrderId
                    : "Нет брони"
            };

        var list = data.ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            list = list
                .Where(x =>
                    (x.NumberTable?.ToString() ?? "").Contains(search) ||
                    (x.Status ?? "").ToLower().Contains(search) ||
                    (x.Zone ?? "").ToLower().Contains(search) ||
                    x.ReservationText.ToLower().Contains(search) ||
                    x.ReservedClientName.ToLower().Contains(search))
                .ToList();
        }

        MainGrid.ItemsSource = list;
    }

    private void ReserveDesk_Click(object sender, RoutedEventArgs e)
    {
        if (_clientId == null)
        {
            MessageBox.Show("У клиента не найден ClientId");
            return;
        }

        if (MainGrid.SelectedItems.Count == 0)
        {
            MessageBox.Show("Выберите один или несколько столиков");
            return;
        }

        var selectedDeskIds = MainGrid.SelectedItems
            .Cast<dynamic>()
            .Select(x => (int)x.DeskId)
            .Distinct()
            .ToList();

        using var db = new AppDbContext();

        var desks = db.Desks
            .Where(x => selectedDeskIds.Contains(x.DeskId))
            .ToList();

        if (desks.Count == 0)
        {
            MessageBox.Show("Столики не найдены");
            return;
        }

        var unavailableDesks = desks
            .Where(x => (x.Status?.Trim().ToLower() ?? "") != "свободен")
            .ToList();

        if (unavailableDesks.Any())
        {
            string numbers = string.Join(", ", unavailableDesks.Select(x => x.NumberTable));
            MessageBox.Show($"Эти столики нельзя забронировать, они не свободны: {numbers}");
            return;
        }

        foreach (var desk in desks)
        {
            var order = new Order
            {
                DateTimeOfCreation = DateTime.Now,
                DateTimeOfClosing = null,
                CommentToOrder = "Бронь клиента",
                DeskId = desk.DeskId,
                StatusOrderId = 1,
                ClientId = _clientId,
                WaiterId = null
            };

            desk.Status = "Забронирован";
            db.Orders.Add(order);
        }

        db.SaveChanges();

        string reservedNumbers = string.Join(", ", desks.Select(x => x.NumberTable));
        MessageBox.Show($"Забронированы столики: {reservedNumbers}");

        LoadData();
    }

    private void SitAtDesk_Click(object sender, RoutedEventArgs e)
    {
        if (_clientId == null)
        {
            MessageBox.Show("У клиента не найден ClientId");
            return;
        }

        if (MainGrid.SelectedItem == null)
        {
            MessageBox.Show("Выберите столик");
            return;
        }

        dynamic selected = MainGrid.SelectedItem;

        int deskId = selected.DeskId;

        using var db = new AppDbContext();

        var desk = db.Desks.FirstOrDefault(x => x.DeskId == deskId);

        if (desk == null)
        {
            MessageBox.Show("Столик не найден");
            return;
        }

        var reservation = db.Orders
            .Where(x =>
                x.DeskId == deskId &&
                x.DateTimeOfClosing == null &&
                x.StatusOrderId == 1)
            .OrderByDescending(x => x.OrderId)
            .FirstOrDefault();

        if (reservation == null)
        {
            MessageBox.Show("На этот столик нет активной брони");
            return;
        }

        if (reservation.ClientId != _clientId)
        {
            MessageBox.Show("Вы не можете сесть за этот столик. Он забронирован другим клиентом.");
            return;
        }

        reservation.StatusOrderId = 2;
        reservation.CommentToOrder = "Клиент сел за забронированный столик";

        desk.Status = "Занят";

        db.SaveChanges();

        MessageBox.Show($"Вы сели за столик №{desk.NumberTable}");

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