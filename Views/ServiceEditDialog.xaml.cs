using System.Globalization;
using System.Windows;
using RestaurantDbPractica.Data;
using MenuModel = RestaurantDbPractica.Models.Menu;

namespace RestaurantDbPractica.Views;

public partial class ServiceEditDialog : Window
{
    private readonly MenuModel _item;
    private readonly bool _isEdit;

    public ServiceEditDialog()
    {
        InitializeComponent();
        _item = new MenuModel();
    }

    public ServiceEditDialog(MenuModel item)
    {
        InitializeComponent();
        _item = item;
        _isEdit = true;

        TitleBox.Text = item.Title ?? "";
        DescriptionBox.Text = item.Description ?? "";
        CaloricBox.Text = item.Caloric?.ToString() ?? "";
        PriceBox.Text = item.Price?.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
        CookingTimeBox.Text = item.CookingTime?.ToString() ?? "";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string title = TitleBox.Text.Trim();
        string description = DescriptionBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            MessageBox.Show("Введите название блюда");
            return;
        }

        if (!int.TryParse(CaloricBox.Text.Trim(), out int caloric) || caloric < 0)
        {
            MessageBox.Show("Калорийность должна быть числом не меньше 0");
            return;
        }

        string priceText = PriceBox.Text.Trim().Replace(',', '.');
        if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) || price <= 0)
        {
            MessageBox.Show("Цена должна быть положительным числом");
            return;
        }

        if (!int.TryParse(CookingTimeBox.Text.Trim(), out int cookingTime) || cookingTime < 0)
        {
            MessageBox.Show("Время приготовления должно быть числом не меньше 0");
            return;
        }

        _item.Title = title;
        _item.Description = string.IsNullOrWhiteSpace(description) ? null : description;
        _item.Caloric = caloric;
        _item.Price = price;
        _item.CookingTime = cookingTime;

        using var db = new AppDbContext();

        if (_isEdit)
            db.Menus.Update(_item);
        else
            db.Menus.Add(_item);

        db.SaveChanges();

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
}
