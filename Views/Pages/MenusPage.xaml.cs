using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Views;
using MenuModel = RestaurantDbPractica.Models.Menu;

namespace RestaurantDbPractica.Views.Pages;

public partial class MenusPage : UserControl
{
    public MenusPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();

        MainGrid.ItemsSource = db.Menus
            .AsNoTracking()
            .ToList();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        using var db = new AppDbContext();

        string search = SearchBox.Text.Trim().ToLower();

        MainGrid.ItemsSource = db.Menus
            .AsNoTracking()
            .Where(x =>
                (x.Title ?? "").ToLower().Contains(search) ||
                (x.Description ?? "").ToLower().Contains(search))
            .ToList();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ServiceEditDialog();

        if (dialog.ShowDialog() == true)
            LoadData();
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is not MenuModel item)
        {
            MessageBox.Show("Выберите блюдо");
            return;
        }

        var dialog = new ServiceEditDialog(item);

        if (dialog.ShowDialog() == true)
            LoadData();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is not MenuModel item)
        {
            MessageBox.Show("Выберите блюдо");
            return;
        }

        if (MessageBox.Show(
                "Удалить блюдо?",
                "Удаление",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        using var db = new AppDbContext();

        db.Menus.Remove(item);

        db.SaveChanges();

        LoadData();
    }
}