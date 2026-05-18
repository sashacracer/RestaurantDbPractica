using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Views;

public partial class ClientEditDialog : Window
{
    private readonly Client _item;
    private readonly bool _isEdit;

    public ClientEditDialog()
    {
        InitializeComponent();

        _item = new Client();
    }

    public ClientEditDialog(Client item)
    {
        InitializeComponent();

        _item = item;
        _isEdit = true;

        NameBox.Text = _item.Name ?? "";
        FullNameBox.Text = _item.FullName ?? "";
        EmailBox.Text = _item.Email ?? "";
        PhoneBox.Text = _item.Phone ?? _item.Number ?? "";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string name = NameBox.Text.Trim();
        string fullName = FullNameBox.Text.Trim();
        string email = EmailBox.Text.Trim();
        string phone = NormalizePhone(PhoneBox.Text.Trim());

        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Введите имя клиента");
            return;
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            MessageBox.Show("Введите полное ФИО клиента");
            return;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            MessageBox.Show("Введите email клиента");
            return;
        }

        if (!IsEmailValid(email))
        {
            MessageBox.Show("Введите корректный email. Например: client@mail.ru");
            return;
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            MessageBox.Show("Введите телефон клиента");
            return;
        }

        if (!Regex.IsMatch(phone, @"^\+7\d{10}$"))
        {
            MessageBox.Show("Телефон должен быть в формате +7XXXXXXXXXX. Например: +79991234567");
            return;
        }

        _item.Name = name;
        _item.FullName = fullName;
        _item.Email = email;
        _item.Phone = phone;
        _item.Number = phone;

        using var db = new AppDbContext();

        if (_isEdit)
        {
            db.Clients.Update(_item);
        }
        else
        {
            db.Clients.Add(_item);
        }

        db.SaveChanges();

        MessageBox.Show(_isEdit ? "Клиент обновлён" : "Клиент добавлен");

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private static string NormalizePhone(string rawPhone)
    {
        string digits = new string(rawPhone.Where(char.IsDigit).ToArray());

        if (string.IsNullOrWhiteSpace(digits))
            return "";

        if (digits.StartsWith("8"))
            digits = "7" + digits.Substring(1);

        if (!digits.StartsWith("7"))
            digits = "7" + digits;

        if (digits.Length != 11)
            return rawPhone;

        return "+" + digits;
    }

    private static bool IsEmailValid(string email)
    {
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}