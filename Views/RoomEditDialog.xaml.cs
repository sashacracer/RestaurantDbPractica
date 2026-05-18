using System.Windows;
using System.Windows.Controls;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Views;

public partial class RoomEditDialog : Window
{
    private readonly Desk _item;
    private readonly bool _isEdit;

    public RoomEditDialog()
    {
        InitializeComponent();
        _item = new Desk();
    }

    public RoomEditDialog(Desk item)
    {
        InitializeComponent();
        _item = item;
        _isEdit = true;

        NumberBox.Text = item.NumberTable?.ToString() ?? "";
        AmountBox.Text = item.Amount?.ToString() ?? "";
        SetComboBoxValue(StatusBox, item.Status ?? "Свободен");
        SetComboBoxValue(ZoneBox, item.Zone ?? "Основной зал");
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(NumberBox.Text.Trim(), out int numberTable) || numberTable <= 0)
        {
            MessageBox.Show("Номер столика должен быть положительным числом");
            return;
        }

        if (!int.TryParse(AmountBox.Text.Trim(), out int amount) || amount <= 0)
        {
            MessageBox.Show("Количество мест должно быть положительным числом");
            return;
        }

        _item.NumberTable = numberTable;
        _item.Amount = amount;
        _item.Status = ((ComboBoxItem)StatusBox.SelectedItem).Content.ToString();
        _item.Zone = ((ComboBoxItem)ZoneBox.SelectedItem).Content.ToString();

        using var db = new AppDbContext();

        if (_isEdit)
            db.Desks.Update(_item);
        else
            db.Desks.Add(_item);

        db.SaveChanges();

        DialogResult = true;
        Close();
    }

    private static void SetComboBoxValue(ComboBox box, string value)
    {
        foreach (ComboBoxItem item in box.Items)
        {
            if ((item.Content?.ToString() ?? "") == value)
            {
                box.SelectedItem = item;
                return;
            }
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
}
