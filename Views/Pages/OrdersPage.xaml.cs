using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;
using RestaurantDbPractica.Views;

namespace RestaurantDbPractica.Views.Pages;

public partial class OrdersPage : UserControl
{
    public OrdersPage()
    {
        InitializeComponent();
        LoadData();
    }

    public OrdersPage(string role, int? clientId) : this() { }

    private void LoadData()
    {
        using var db = new AppDbContext();
        MainGrid.ItemsSource = db.Orders.AsNoTracking().OrderByDescending(x => x.OrderId).ToList();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        using var db = new AppDbContext();

        string search = SearchBox.Text.Trim().ToLower();

        MainGrid.ItemsSource = db.Orders
            .AsNoTracking()
            .Where(x =>
                x.OrderId.ToString().Contains(search) ||
                (x.CommentToOrder ?? "").ToLower().Contains(search))
            .OrderByDescending(x => x.OrderId)
            .ToList();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new BookingEditDialog();

        if (dialog.ShowDialog() == true)
            LoadData();
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is not Order order)
        {
            MessageBox.Show("Выберите заказ");
            return;
        }

        var dialog = new BookingEditDialog(order);

        if (dialog.ShowDialog() == true)
            LoadData();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is not Order order)
        {
            MessageBox.Show("Выберите заказ");
            return;
        }

        if (MessageBox.Show("Удалить заказ и его состав/оплаты?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        using var db = new AppDbContext();

        var compositions = db.OrderCompositions.Where(x => x.OrderId == order.OrderId).ToList();
        var payments = db.Payments.Where(x => x.OrderId == order.OrderId).ToList();

        db.OrderCompositions.RemoveRange(compositions);
        db.Payments.RemoveRange(payments);
        db.Orders.Attach(order);
        db.Orders.Remove(order);
        db.SaveChanges();

        LoadData();
    }
}
