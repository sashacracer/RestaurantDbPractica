using System;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Views;

public partial class PaymentEditDialog : Window
{
    private readonly Payment _item;
    private readonly bool _isEdit;

    public PaymentEditDialog()
    {
        InitializeComponent();
        _item = new Payment
        {
            DateTime = DateTime.Now,
            PaymentStatus = "Ожидает подтверждения",
            PaymentMethod = "Карта"
        };
        DateTimeBox.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
    }

    public PaymentEditDialog(Payment item)
    {
        InitializeComponent();
        _item = item;
        _isEdit = true;

        OrderIdBox.Text = item.OrderId?.ToString() ?? "";
        DateTimeBox.Text = item.DateTime?.ToString("dd.MM.yyyy HH:mm") ?? DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        SetComboBoxValue(PaymentMethodBox, item.PaymentMethod ?? "Карта");
        SetComboBoxValue(PaymentStatusBox, item.PaymentStatus ?? "Ожидает подтверждения");
        TotalAmountBox.Text = item.TotalAmount?.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(OrderIdBox.Text.Trim(), out int orderId) || orderId <= 0)
        {
            MessageBox.Show("Введите корректный Order ID");
            return;
        }

        if (!DateTime.TryParse(DateTimeBox.Text.Trim(), out DateTime dateTime))
        {
            MessageBox.Show("Введите дату в формате дд.мм.гггг чч:мм");
            return;
        }

        string totalText = TotalAmountBox.Text.Trim().Replace(',', '.');
        if (!decimal.TryParse(totalText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal totalAmount) || totalAmount < 0)
        {
            MessageBox.Show("Сумма должна быть числом не меньше 0");
            return;
        }

        using var db = new AppDbContext();

        if (!db.Orders.Any(x => x.OrderId == orderId))
        {
            MessageBox.Show("Заказ с таким Order ID не найден");
            return;
        }

        _item.OrderId = orderId;
        _item.DateTime = dateTime;
        _item.PaymentMethod = ((ComboBoxItem)PaymentMethodBox.SelectedItem).Content.ToString();
        _item.PaymentStatus = ((ComboBoxItem)PaymentStatusBox.SelectedItem).Content.ToString();
        _item.TotalAmount = totalAmount;

        if (_isEdit)
            db.Payments.Update(_item);
        else
            db.Payments.Add(_item);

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
