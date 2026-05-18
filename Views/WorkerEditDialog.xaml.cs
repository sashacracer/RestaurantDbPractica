using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Views;

public partial class WorkerEditDialog : Window
{
    private readonly Waiter _item;
    private readonly bool _isEdit;

    public WorkerEditDialog()
    {
        InitializeComponent();

        _item = new Waiter();
    }

    public WorkerEditDialog(Waiter item)
    {
        InitializeComponent();

        _item = item;
        _isEdit = true;

        NameBox.Text = _item.Name ?? "";
        NumberBox.Text = _item.Number ?? "";

        SetComboValue(ChangeBox, _item.Change ?? "Дневная");

        using var db = new AppDbContext();

        var user = db.AppUsers.FirstOrDefault(x => x.WaiterId == _item.WaiterId);

        if (user != null)
        {
            LoginBox.Text = user.Login;
            PasswordBox.Password = "";
            ConfirmPasswordBox.Password = "";
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string name = NameBox.Text.Trim();
        string phone = NormalizePhone(NumberBox.Text.Trim());
        string change = GetComboValue(ChangeBox);
        string login = LoginBox.Text.Trim();
        string password = PasswordBox.Password;
        string confirmPassword = ConfirmPasswordBox.Password;

        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Введите ФИО официанта");
            return;
        }

        if (string.IsNullOrWhiteSpace(phone))
        {
            MessageBox.Show("Введите телефон официанта");
            return;
        }

        if (!Regex.IsMatch(phone, @"^\+7\d{10}$"))
        {
            MessageBox.Show("Телефон должен быть в формате +7XXXXXXXXXX. Например: +79991234567");
            return;
        }

        if (string.IsNullOrWhiteSpace(change))
        {
            MessageBox.Show("Выберите смену");
            return;
        }

        using var db = new AppDbContext();

        if (_isEdit)
        {
            var waiter = db.Waiters.FirstOrDefault(x => x.WaiterId == _item.WaiterId);

            if (waiter == null)
            {
                MessageBox.Show("Официант не найден");
                return;
            }

            waiter.Name = name;
            waiter.Number = phone;
            waiter.Change = change;

            var user = db.AppUsers.FirstOrDefault(x => x.WaiterId == waiter.WaiterId);

            if (!string.IsNullOrWhiteSpace(login))
            {
                bool loginExists = db.AppUsers.Any(x =>
                    x.Login == login &&
                    x.UserId != (user != null ? user.UserId : 0));

                if (loginExists)
                {
                    MessageBox.Show("Такой логин уже существует");
                    return;
                }

                if (user == null)
                {
                    if (string.IsNullOrWhiteSpace(password))
                    {
                        MessageBox.Show("Введите пароль для аккаунта официанта");
                        return;
                    }

                    if (password != confirmPassword)
                    {
                        MessageBox.Show("Пароли не совпадают");
                        return;
                    }

                    if (!IsPasswordValid(password))
                    {
                        MessageBox.Show("Пароль: минимум 8 символов, заглавная буква, цифра и спецсимвол @$!%*?&");
                        return;
                    }

                    db.AppUsers.Add(new AppUser
                    {
                        Login = login,
                        Password = HashHelper.HashPassword(password),
                        Role = "waiter",
                        ClientId = null,
                        WaiterId = waiter.WaiterId
                    });
                }
                else
                {
                    user.Login = login;
                    user.Role = "waiter";
                    user.ClientId = null;
                    user.WaiterId = waiter.WaiterId;

                    if (!string.IsNullOrWhiteSpace(password))
                    {
                        if (password != confirmPassword)
                        {
                            MessageBox.Show("Пароли не совпадают");
                            return;
                        }

                        if (!IsPasswordValid(password))
                        {
                            MessageBox.Show("Пароль: минимум 8 символов, заглавная буква, цифра и спецсимвол @$!%*?&");
                            return;
                        }

                        user.Password = HashHelper.HashPassword(password);
                    }
                }
            }

            db.SaveChanges();

            MessageBox.Show("Официант обновлён");
            DialogResult = true;
            Close();
            return;
        }

        if (string.IsNullOrWhiteSpace(login))
        {
            MessageBox.Show("Введите логин для официанта");
            return;
        }

        if (db.AppUsers.Any(x => x.Login == login))
        {
            MessageBox.Show("Такой логин уже существует");
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Введите пароль");
            return;
        }

        if (password != confirmPassword)
        {
            MessageBox.Show("Пароли не совпадают");
            return;
        }

        if (!IsPasswordValid(password))
        {
            MessageBox.Show("Пароль: минимум 8 символов, заглавная буква, цифра и спецсимвол @$!%*?&");
            return;
        }

        var newWaiter = new Waiter
        {
            Name = name,
            Number = phone,
            Change = change
        };

        db.Waiters.Add(newWaiter);
        db.SaveChanges();

        var newUser = new AppUser
        {
            Login = login,
            Password = HashHelper.HashPassword(password),
            Role = "waiter",
            ClientId = null,
            WaiterId = newWaiter.WaiterId
        };

        db.AppUsers.Add(newUser);
        db.SaveChanges();

        MessageBox.Show("Официант добавлен. Теперь он может войти в систему.");
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private static bool IsPasswordValid(string password)
    {
        return Regex.IsMatch(password, @"^(?=.*[A-ZА-Я])(?=.*\d)(?=.*[@$!%*?&]).{8,}$");
    }

    private static string NormalizePhone(string rawPhone)
    {
        string digits = new string(rawPhone.Where(char.IsDigit).ToArray());

        if (digits.StartsWith("8"))
            digits = "7" + digits[1..];

        if (!digits.StartsWith("7"))
            digits = "7" + digits;

        if (digits.Length != 11)
            return rawPhone;

        return "+" + digits;
    }

    private static string GetComboValue(ComboBox comboBox)
    {
        if (comboBox.SelectedItem is ComboBoxItem item)
            return item.Content?.ToString() ?? "";

        return comboBox.Text.Trim();
    }

    private static void SetComboValue(ComboBox comboBox, string value)
    {
        foreach (var obj in comboBox.Items)
        {
            if (obj is ComboBoxItem item && item.Content?.ToString() == value)
            {
                comboBox.SelectedItem = item;
                return;
            }
        }

        comboBox.Text = value;
    }
}