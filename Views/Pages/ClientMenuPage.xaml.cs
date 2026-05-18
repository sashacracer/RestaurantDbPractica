using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Views.Pages;

public partial class ClientMenuPage : UserControl
{
    private readonly int? _clientId;

    public ClientMenuPage(int? clientId)
    {
        InitializeComponent();

        _clientId = clientId;

        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();

        string search = SearchBox.Text.Trim().ToLower();

        var query = db.Menus.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                (x.Title ?? "").ToLower().Contains(search) ||
                (x.Description ?? "").ToLower().Contains(search));
        }

        MainGrid.ItemsSource = query
            .Select(x => new
            {
                x.MenuId,
                x.Title,
                x.Description,
                x.Caloric,
                x.Price,
                x.CookingTime
            })
            .ToList();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        LoadData();
    }

    private void AddDish_Click(object sender, RoutedEventArgs e)
    {
        if (_clientId == null)
        {
            MessageBox.Show("Ошибка: у клиента не найден ClientId");
            return;
        }

        if (MainGrid.SelectedItem == null)
        {
            MessageBox.Show("Выберите блюдо");
            return;
        }

        if (!int.TryParse(AmountBox.Text, out int amount) || amount <= 0)
        {
            MessageBox.Show("Введите корректное количество");
            return;
        }

        dynamic selected = MainGrid.SelectedItem;

        int menuId = selected.MenuId;

        using var db = new AppDbContext();

        var activeOrder = db.Orders
            .Where(x => x.ClientId == _clientId && x.DateTimeOfClosing == null)
            .OrderByDescending(x => x.OrderId)
            .FirstOrDefault();

        if (activeOrder == null)
        {
            MessageBox.Show("Сначала забронируйте столик");
            return;
        }

        var menu = db.Menus.FirstOrDefault(x => x.MenuId == menuId);

        if (menu == null)
        {
            MessageBox.Show("Блюдо не найдено");
            return;
        }

        string dishComment = DishCommentBox.Text.Trim();

        var existingItem = db.OrderCompositions
            .FirstOrDefault(x =>
                x.OrderId == activeOrder.OrderId &&
                x.MenuId == menuId &&
                x.CommentToDish == dishComment);

        if (existingItem != null)
        {
            existingItem.Amount = (existingItem.Amount ?? 0) + amount;
        }
        else
        {
            var item = new OrderComposition
            {
                OrderId = activeOrder.OrderId,
                MenuId = menuId,
                Amount = amount,
                CommentToDish = dishComment
            };

            db.OrderCompositions.Add(item);
        }

        db.SaveChanges();

        MessageBox.Show("Блюдо добавлено в заказ");

        AmountBox.Text = "1";
        DishCommentBox.Text = "";
    }
}