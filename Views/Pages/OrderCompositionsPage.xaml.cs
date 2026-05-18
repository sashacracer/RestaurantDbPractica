using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;

namespace RestaurantDbPractica.Views.Pages;

public partial class OrderCompositionsPage : UserControl
{
    public OrderCompositionsPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();

        string search = SearchBox.Text.Trim().ToLower();

        var rawData =
            from o in db.Orders.AsNoTracking()

            join c in db.Clients.AsNoTracking()
                on o.ClientId equals c.ClientId into clientJoin
            from c in clientJoin.DefaultIfEmpty()

            join d in db.Desks.AsNoTracking()
                on o.DeskId equals d.DeskId into deskJoin
            from d in deskJoin.DefaultIfEmpty()

            join st in db.StatusOrders.AsNoTracking()
                on o.StatusOrderId equals st.StatusOrderId into statusJoin
            from st in statusJoin.DefaultIfEmpty()

            join oc in db.OrderCompositions.AsNoTracking()
                on o.OrderId equals oc.OrderId into compJoin
            from oc in compJoin.DefaultIfEmpty()

            join m in db.Menus.AsNoTracking()
                on oc.MenuId equals m.MenuId into menuJoin
            from m in menuJoin.DefaultIfEmpty()

            select new
            {
                o.OrderId,
                o.DateTimeOfCreation,
                ClientName = c != null
                    ? (c.FullName ?? c.Name ?? "Клиент без имени")
                    : "Клиент не найден",

                DeskNumber = d != null && d.NumberTable != null
                    ? d.NumberTable.ToString()
                    : "-",

                StatusText = st != null
                    ? (st.Title ?? "Без статуса")
                    : "Без статуса",

                OrderComId = oc != null ? oc.OrderComId : 0,

                DishTitle = m != null
                    ? (m.Title ?? "Блюдо без названия")
                    : "Блюдо не найдено",

                Amount = oc != null
                    ? (oc.Amount ?? 0)
                    : 0,

                Price = m != null
                    ? (m.Price ?? 0)
                    : 0,

                CommentToDish = oc != null
                    ? (oc.CommentToDish ?? "")
                    : ""
            };

        var list = rawData.ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            list = list
                .Where(x =>
                    x.OrderId.ToString().Contains(search) ||
                    x.ClientName.ToLower().Contains(search) ||
                    x.DishTitle.ToLower().Contains(search) ||
                    x.CommentToDish.ToLower().Contains(search))
                .ToList();
        }

        var grouped = list
            .GroupBy(x => new
            {
                x.OrderId,
                x.DateTimeOfCreation,
                x.ClientName,
                x.DeskNumber,
                x.StatusText
            })
            .OrderByDescending(g => g.Key.OrderId)
            .Select(g =>
            {
                var items = g
                    .Where(x => x.OrderComId != 0)
                    .Select(x => new OrderDishViewModel
                    {
                        DishTitle = x.DishTitle,
                        Amount = x.Amount,
                        Price = x.Price,
                        Sum = x.Price * x.Amount,
                        CommentToDish = x.CommentToDish
                    })
                    .ToList();

                decimal total = items.Sum(x => x.Sum);

                return new OrderGroupViewModel
                {
                    OrderId = g.Key.OrderId,
                    OrderTitle = $"Заказ №{g.Key.OrderId}",
                    OrderDate = g.Key.DateTimeOfCreation?.ToString("dd.MM.yyyy HH:mm") ?? "",
                    ClientName = g.Key.ClientName,
                    DeskText = $"Столик: {g.Key.DeskNumber}",
                    StatusText = g.Key.StatusText,
                    Total = total,
                    Items = items,
                    IsExpanded = false
                };
            })
            .ToList();

        OrdersList.ItemsSource = grouped;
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

public class OrderGroupViewModel
{
    public int OrderId { get; set; }

    public string OrderTitle { get; set; } = "";

    public string OrderDate { get; set; } = "";

    public string ClientName { get; set; } = "";

    public string DeskText { get; set; } = "";

    public string StatusText { get; set; } = "";

    public decimal Total { get; set; }

    public string TotalText => $"{Total.ToString("0.00", CultureInfo.InvariantCulture)} ₽";

    public bool IsExpanded { get; set; }

    public List<OrderDishViewModel> Items { get; set; } = new();
}

public class OrderDishViewModel
{
    public string DishTitle { get; set; } = "";

    public int Amount { get; set; }

    public decimal Price { get; set; }

    public decimal Sum { get; set; }

    public string CommentToDish { get; set; } = "";

    public string PriceText => $"{Price.ToString("0.00", CultureInfo.InvariantCulture)} ₽";

    public string SumText => $"{Sum.ToString("0.00", CultureInfo.InvariantCulture)} ₽";
}