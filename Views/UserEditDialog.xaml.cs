using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Views;

public partial class UserEditDialog : Window
{
    private readonly AppUser _item;
    private readonly bool _isEdit;

    public UserEditDialog()
    {
        InitializeComponent();
        _item = new AppUser();
    }

    public UserEditDialog(AppUser item)
    {
        InitializeComponent();
        _item = item;
        _isEdit = true;

        LoginBox.Text = _item.Login;
        PasswordBox.Text = _item.Password;
        SetComboBoxValue(RoleBox, _item.Role);
        ClientIdBox.Text = _item.ClientId?.ToString() ?? "";
        WaiterIdBox.Text = _item.WaiterId?.ToString() ?? "";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginBox.Text.Trim();
        string password = PasswordBox.Text.Trim();
        string role = ((ComboBoxItem)RoleBox.SelectedItem).Content.ToString()!;

        if (string.IsNullOrWhiteSpace(login))
        {
            MessageBox.Show("Введите логин");
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Введите пароль или хеш пароля");
            return;
        }

        int? clientId = ParseNullableInt(ClientIdBox.Text.Trim());
        int? waiterId = ParseNullableInt(WaiterIdBox.Text.Trim());

        if (role == "client" && clientId == null)
        {
            MessageBox.Show("Для роли client нужно указать Client ID");
            return;
        }

        if (role == "waiter" && waiterId == null)
        {
            MessageBox.Show("Для роли waiter нужно указать Waiter ID");
            return;
        }

        using var db = new AppDbContext();

        bool loginExists = db.AppUsers.Any(x => x.Login == login && x.UserId != _item.UserId);
        if (loginExists)
        {
            MessageBox.Show("Такой логин уже существует");
            return;
        }

        if (role == "client" && !db.Clients.Any(x => x.ClientId == clientId))
        {
            MessageBox.Show("Клиент с таким Client ID не найден");
            return;
        }

        if (role == "waiter" && !db.Waiters.Any(x => x.WaiterId == waiterId))
        {
            MessageBox.Show("Официант с таким Waiter ID не найден");
            return;
        }

        _item.Login = login;
        _item.Password = IsSha256Hex(password) ? password : HashHelper.HashPassword(password);
        _item.Role = role;
        _item.ClientId = role == "client" ? clientId : null;
        _item.WaiterId = role == "waiter" ? waiterId : null;

        if (_isEdit)
            db.AppUsers.Update(_item);
        else
            db.AppUsers.Add(_item);

        db.SaveChanges();

        DialogResult = true;
        Close();
    }

    private static int? ParseNullableInt(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return int.TryParse(value, out int result) && result > 0 ? result : null;
    }

    private static bool IsSha256Hex(string value)
    {
        return Regex.IsMatch(value, "^[A-Fa-f0-9]{64}$");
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
