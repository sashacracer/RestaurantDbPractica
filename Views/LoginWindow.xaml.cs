using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using RestaurantDbPractica.Data;

namespace RestaurantDbPractica.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void LoginClick(object sender, RoutedEventArgs e)
    {
        using var db = new AppDbContext();

        string login = LoginBox.Text.Trim();
        string hash = HashHelper.HashPassword(PasswordBox.Password);

        var user = db.AppUsers
            .FirstOrDefault(u => u.Login == login && u.Password == hash);

        if (user == null)
        {
            MessageBox.Show("Неверный логин или пароль");
            return;
        }

        string userName = user.Login;

        if (user.ClientId != null)
        {
            var client = db.Clients.AsNoTracking()
                .FirstOrDefault(c => c.ClientId == user.ClientId);

            if (client != null)
                userName = client.FullName ?? client.Name ?? user.Login;
        }

        var mainWindow = new MainWindow(
            user.Role,
            user.UserId,
            user.ClientId,
            user.WaiterId,
            userName
        );

        mainWindow.Show();
        Close();
    }

    private void Register_Click(object sender, RoutedEventArgs e)
    {
        var registerWindow = new RegisterWindow
        {
            Owner = this
        };

        registerWindow.ShowDialog();
    }
}