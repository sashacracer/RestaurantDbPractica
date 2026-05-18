using System.Windows;

namespace RestaurantDbPractica.Views;

public partial class ExportFilterDialog : Window
{
    public ExportFilterDialog()
    {
        InitializeComponent();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
}
