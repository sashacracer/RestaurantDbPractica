using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Views;

public partial class RegisterWindow : Window
{
    public RegisterWindow() => InitializeComponent();

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginBox.Text.Trim();
        string password = PasswordBox.Password;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(FullNameBox.Text) ||
            string.IsNullOrWhiteSpace(PhoneBox.Text) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Заполните обязательные поля");
            return;
        }

        if (password != ConfirmPasswordBox.Password)
        {
            MessageBox.Show("Пароли не совпадают");
            return;
        }

        if (!Regex.IsMatch(password, @"^(?=.*[A-ZА-Я])(?=.*\d)(?=.*[@$!%*?&]).{8,}$"))
        {
            MessageBox.Show("Пароль: минимум 8 символов, заглавная буква, цифра и спецсимвол @$!%*?&");
            return;
        }

        using var db = new AppDbContext();

        if (db.AppUsers.Any(u => u.Login == login))
        {
            MessageBox.Show("Такой логин уже существует");
            return;
        }

        string fullName = FullNameBox.Text.Trim();
        string email = EmailBox.Text.Trim();

        if (!string.IsNullOrWhiteSpace(email) && !IsEmailValid(email))
        {
            MessageBox.Show("Email должен быть в формате name@example.com");
            return;
        }

        string rawPhone = PhoneBox.Text.Trim();
        string phoneDigits = new string(rawPhone.Where(char.IsDigit).ToArray());

        if (phoneDigits.StartsWith("8"))
            phoneDigits = "7" + phoneDigits.Substring(1);

        if (!phoneDigits.StartsWith("7"))
            phoneDigits = "7" + phoneDigits;

        if (phoneDigits.Length != 11)
        {
            MessageBox.Show("Телефон должен быть в формате +7 (999) 999-99-99");
            return;
        }

        string phone = "+" + phoneDigits;

        var client = new Client
        {
            Name = fullName,
            FullName = fullName,
            Number = phone,
            Phone = phone,
            Email = email
        };
        db.Clients.Add(client);
        db.SaveChanges();

        db.AppUsers.Add(new AppUser { Login = login, Password = HashHelper.HashPassword(password), Role = "client", ClientId = client.ClientId });
        db.SaveChanges();

        MessageBox.Show("Регистрация успешна");
        Close();
    }
    private static bool IsEmailValid(string email)
    {
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    private bool _isFormattingPhone;

    private void PhoneBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsDigit);
    }

    private void PhoneBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        if (_isFormattingPhone)
            return;

        _isFormattingPhone = true;

        string digits = new string(PhoneBox.Text.Where(char.IsDigit).ToArray());

        if (digits.StartsWith("8"))
            digits = "7" + digits.Substring(1);

        if (!digits.StartsWith("7"))
            digits = "7" + digits;

        if (digits.Length > 11)
            digits = digits.Substring(0, 11);

        string formatted = "+7";

        if (digits.Length > 1)
            formatted += " (" + digits.Substring(1, Math.Min(3, digits.Length - 1));

        if (digits.Length >= 4)
            formatted += ") " + digits.Substring(4, Math.Min(3, digits.Length - 4));

        if (digits.Length >= 7)
            formatted += "-" + digits.Substring(7, Math.Min(2, digits.Length - 7));

        if (digits.Length >= 9)
            formatted += "-" + digits.Substring(9, Math.Min(2, digits.Length - 9));

        PhoneBox.Text = formatted;
        PhoneBox.CaretIndex = PhoneBox.Text.Length;

        _isFormattingPhone = false;
    }
}
