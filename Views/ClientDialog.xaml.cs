using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Views;

public partial class ClientDialog : Window
{
    private readonly Client _item;
    private readonly bool _isEdit;

    public ClientDialog()
    {
        InitializeComponent();
        _item = new Client();
    }

    public ClientDialog(Client item)
    {
        InitializeComponent();
        _item = item;
        _isEdit = true;

        FullNameBox.Text = _item.FullName ?? _item.Name ?? "";
        PhoneBox.Text = _item.Phone ?? _item.Number ?? "";
        EmailBox.Text = _item.Email ?? "";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string fullName = FullNameBox.Text.Trim();
        string phone = NormalizeRussianPhone(PhoneBox.Text.Trim());
        string email = EmailBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(fullName))
        {
            MessageBox.Show("Введите ФИО клиента");
            return;
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            MessageBox.Show("Телефон должен быть в формате +7XXXXXXXXXX");
            return;
        }

        if (!string.IsNullOrWhiteSpace(email) && !IsEmailValid(email))
        {
            MessageBox.Show("Email должен быть в формате name@example.com");
            return;
        }

        _item.FullName = fullName;
        _item.Name = fullName;
        _item.Phone = phone;
        _item.Number = phone;
        _item.Email = string.IsNullOrWhiteSpace(email) ? null : email;

        using var db = new AppDbContext();

        if (_isEdit)
            db.Clients.Update(_item);
        else
            db.Clients.Add(_item);

        db.SaveChanges();

        DialogResult = true;
        Close();
    }

    private static string NormalizeRussianPhone(string value)
    {
        string digits = new string(value.Where(char.IsDigit).ToArray());

        if (digits.StartsWith("8"))
            digits = "7" + digits[1..];

        if (!digits.StartsWith("7"))
            digits = "7" + digits;

        return digits.Length == 11 ? "+" + digits : "";
    }

    private static bool IsEmailValid(string email)
    {
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
}
