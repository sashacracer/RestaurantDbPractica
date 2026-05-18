using System;
using System.Linq;
using System.Windows;
using RestaurantDbPractica.Data;
using RestaurantDbPractica.Models;

namespace RestaurantDbPractica.Views;

public partial class BookingEditDialog : Window
{
    private readonly Order _item;
    private readonly bool _isEdit;

    public BookingEditDialog()
    {
        InitializeComponent();
        _item = new Order
        {
            DateTimeOfCreation = DateTime.Now,
            StatusOrderId = 1
        };
        DateTimeOfCreationBox.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        StatusOrderIdBox.Text = "1";
    }

    public BookingEditDialog(Order item)
    {
        InitializeComponent();
        _item = item;
        _isEdit = true;

        DateTimeOfCreationBox.Text = item.DateTimeOfCreation?.ToString("dd.MM.yyyy HH:mm") ?? "";
        DateTimeOfClosingBox.Text = item.DateTimeOfClosing?.ToString("dd.MM.yyyy HH:mm") ?? "";
        CommentToOrderBox.Text = item.CommentToOrder ?? "";
        DeskIdBox.Text = item.DeskId?.ToString() ?? "";
        StatusOrderIdBox.Text = item.StatusOrderId?.ToString() ?? "";
        ClientIdBox.Text = item.ClientId?.ToString() ?? "";
        WaiterIdBox.Text = item.WaiterId?.ToString() ?? "";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!DateTime.TryParse(DateTimeOfCreationBox.Text.Trim(), out DateTime creationDate))
        {
            MessageBox.Show("Введите дату создания в формате дд.мм.гггг чч:мм");
            return;
        }

        DateTime? closingDate = null;
        if (!string.IsNullOrWhiteSpace(DateTimeOfClosingBox.Text))
        {
            if (!DateTime.TryParse(DateTimeOfClosingBox.Text.Trim(), out DateTime parsedClosingDate))
            {
                MessageBox.Show("Введите дату закрытия в формате дд.мм.гггг чч:мм или оставьте поле пустым");
                return;
            }

            if (parsedClosingDate < creationDate)
            {
                MessageBox.Show("Дата закрытия не может быть раньше даты создания");
                return;
            }

            closingDate = parsedClosingDate;
        }

        int? deskId = ParseNullableInt(DeskIdBox.Text.Trim());
        int? statusOrderId = ParseNullableInt(StatusOrderIdBox.Text.Trim());
        int? clientId = ParseNullableInt(ClientIdBox.Text.Trim());
        int? waiterId = ParseNullableInt(WaiterIdBox.Text.Trim());

        if (deskId == null)
        {
            MessageBox.Show("Укажите Desk ID");
            return;
        }

        if (statusOrderId == null)
        {
            MessageBox.Show("Укажите StatusOrder ID");
            return;
        }

        using var db = new AppDbContext();

        if (!db.Desks.Any(x => x.DeskId == deskId))
        {
            MessageBox.Show("Столик с таким Desk ID не найден");
            return;
        }

        if (!db.StatusOrders.Any(x => x.StatusOrderId == statusOrderId))
        {
            MessageBox.Show("Статус с таким StatusOrder ID не найден");
            return;
        }

        if (clientId != null && !db.Clients.Any(x => x.ClientId == clientId))
        {
            MessageBox.Show("Клиент с таким Client ID не найден");
            return;
        }

        if (waiterId != null && !db.Waiters.Any(x => x.WaiterId == waiterId))
        {
            MessageBox.Show("Официант с таким Waiter ID не найден");
            return;
        }

        _item.DateTimeOfCreation = creationDate;
        _item.DateTimeOfClosing = closingDate;
        _item.CommentToOrder = string.IsNullOrWhiteSpace(CommentToOrderBox.Text) ? null : CommentToOrderBox.Text.Trim();
        _item.DeskId = deskId;
        _item.StatusOrderId = statusOrderId;
        _item.ClientId = clientId;
        _item.WaiterId = waiterId;

        if (_isEdit)
            db.Orders.Update(_item);
        else
            db.Orders.Add(_item);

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

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
}
