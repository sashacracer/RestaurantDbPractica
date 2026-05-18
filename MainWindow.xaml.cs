using System.Windows;
using RestaurantDbPractica.Views;
using RestaurantDbPractica.Views.Pages;

namespace RestaurantDbPractica;

public partial class MainWindow : Window
{
    private readonly string _role;
    private readonly int? _clientId;
    private readonly int? _waiterId;

    public MainWindow(string role, int userId, int? clientId, int? waiterId, string userName)
    {
        InitializeComponent();

        _role = role;
        _clientId = clientId;
        _waiterId = waiterId;

        string roleText = _role switch
        {
            "admin" => "Роль: Администратор",
            "client" => "Роль: Клиент",
            "waiter" => "Роль: Официант",
            _ => $"Роль: {_role}"
        };

        RoleText.Text = roleText;
        UserNameText.Text = $"Пользователь: {userName}";

        ConfigureMenu();

        MainContent.Content = _role switch
        {
            "client" => new ClientOrdersPage(_clientId),
            "waiter" => new WaiterDesksPage(_waiterId),
            _ => new ClientsPage()
        };
    }

    private void ConfigureMenu()
    {
        ClientsButton.Visibility = _role is "admin" or "manager"
            ? Visibility.Visible
            : Visibility.Collapsed;

        WaitersButton.Visibility = _role == "admin"
            ? Visibility.Visible
            : Visibility.Collapsed;

        DesksButton.Visibility = _role is "admin" or "manager" or "client" or "waiter"
            ? Visibility.Visible
            : Visibility.Collapsed;

        MenusButton.Visibility = _role is "admin" or "manager" or "client"
            ? Visibility.Visible
            : Visibility.Collapsed;

        OrdersButton.Visibility = Visibility.Visible;

        CompositionsButton.Visibility = _role is "admin" or "manager" or "waiter"
            ? Visibility.Visible
            : Visibility.Collapsed;

        PaymentsButton.Visibility = _role is "admin" or "manager" or "waiter"
            ? Visibility.Visible
            : Visibility.Collapsed;

        UsersButton.Visibility = _role == "admin"
            ? Visibility.Visible
            : Visibility.Collapsed;

        ExcelButton.Visibility = _role is "admin" or "manager"
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void Clients_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new ClientsPage();
    }

    private void Waiters_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new WaitersPage();
    }

    private void Desks_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = _role switch
        {
            "client" => new ClientDesksPage(_clientId),
            "waiter" => new WaiterDesksPage(_waiterId),
            _ => new DesksPage()
        };
    }

    private void Menus_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = _role == "client"
            ? new ClientMenuPage(_clientId)
            : new MenusPage();
    }

    private void Orders_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = _role switch
        {
            "client" => new ClientOrdersPage(_clientId),
            "waiter" => new WaiterOrdersPage(_waiterId),
            _ => new OrdersPage(_role, _clientId)
        };
    }

    private void Compositions_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new OrderCompositionsPage();
    }

    private void Payments_Click(object sender, RoutedEventArgs e)
{
    MainContent.Content = _role == "waiter"
        ? new WaiterPaymentsPage(_waiterId)
        : new PaymentsPage();
}

    private void Users_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new UsersPage();
    }

    private void Excel_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new ExcelReportPage();
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Выйти?", "Выход", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}