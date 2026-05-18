using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;
using RestaurantDbPractica.Views;

namespace RestaurantDbPractica.Views.Pages;

public partial class DesksPage : UserControl
{
    public DesksPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();
        MainGrid.ItemsSource = db.Desks.AsNoTracking().ToList();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => LoadData();

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new RoomEditDialog();
        if (dialog.ShowDialog() == true) LoadData();
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is not Desk item)
        {
            MessageBox.Show("Выберите запись");
            return;
        }
        var dialog = new RoomEditDialog(item);
        if (dialog.ShowDialog() == true) LoadData();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is not Desk item)
        {
            MessageBox.Show("Выберите запись");
            return;
        }
        if (MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        using var db = new AppDbContext();
        db.Desks.Remove(item);
        db.SaveChanges();
        LoadData();
    }
}
