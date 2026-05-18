using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;
using RestaurantDbPractica.Views;

namespace RestaurantDbPractica.Views.Pages;

public partial class ClientsPage : UserControl
{
    public ClientsPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();
        MainGrid.ItemsSource = db.Clients.AsNoTracking().ToList();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => LoadData();

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ClientEditDialog();
        if (dialog.ShowDialog() == true) LoadData();
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is not Client item)
        {
            MessageBox.Show("Выберите запись");
            return;
        }
        var dialog = new ClientEditDialog(item);
        if (dialog.ShowDialog() == true) LoadData();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is not Client item)
        {
            MessageBox.Show("Выберите клиента");
            return;
        }

        if (MessageBox.Show(
                "Удалить клиента и его учётную запись?",
                "Удаление",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            return;
        }

        using var db = new AppDbContext();

        var client = db.Clients
            .FirstOrDefault(x => x.ClientId == item.ClientId);

        if (client == null)
        {
            MessageBox.Show("Клиент не найден");
            return;
        }

        var users = db.AppUsers
            .Where(x => x.ClientId == client.ClientId)
            .ToList();

        if (users.Any())
        {
            db.AppUsers.RemoveRange(users);
        }

        db.Clients.Remove(client);

        try
        {
            db.SaveChanges();

            MessageBox.Show("Клиент и связанный пользователь удалены");
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Ошибка удаления клиента:\n\n" +
                ex.Message + "\n\n" +
                "InnerException:\n" +
                ex.InnerException?.Message
            );
        }
    }
}
