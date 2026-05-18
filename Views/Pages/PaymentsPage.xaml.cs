using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;
using RestaurantDbPractica.Services;
using RestaurantDbPractica.Views;

namespace RestaurantDbPractica.Views.Pages;

public partial class PaymentsPage : UserControl
{
    public PaymentsPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();

        MainGrid.ItemsSource = db.Payments
            .AsNoTracking()
            .OrderByDescending(x => x.PaymentId)
            .ToList();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        using var db = new AppDbContext();

        string search = SearchBox.Text.Trim().ToLower();

        MainGrid.ItemsSource = db.Payments
            .AsNoTracking()
            .Where(x =>
                x.PaymentId.ToString().Contains(search) ||
                (x.PaymentMethod ?? "").ToLower().Contains(search) ||
                (x.PaymentStatus ?? "").ToLower().Contains(search))
            .OrderByDescending(x => x.PaymentId)
            .ToList();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new PaymentEditDialog();

        if (dialog.ShowDialog() == true)
            LoadData();
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is not Payment payment)
        {
            MessageBox.Show("Выберите оплату");
            return;
        }

        var dialog = new PaymentEditDialog(payment);

        if (dialog.ShowDialog() == true)
            LoadData();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is not Payment payment)
        {
            MessageBox.Show("Выберите оплату");
            return;
        }

        if (MessageBox.Show("Удалить оплату?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        using var db = new AppDbContext();

        db.Payments.Attach(payment);
        db.Payments.Remove(payment);
        db.SaveChanges();

        LoadData();
    }

    private void Receipt_Click(object sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is not Payment payment)
        {
            MessageBox.Show("Выберите оплату");
            return;
        }

        try
        {
            ReceiptService.CreateReceipt(payment.PaymentId);
            MessageBox.Show("Чек создан");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка создания чека:\n\n" + ex.Message + "\n\nInnerException:\n" + ex.InnerException?.Message);
        }
    }
}
