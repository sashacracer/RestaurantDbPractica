using System.Windows;

namespace RestaurantDbPractica.Views;

public partial class EntityDialogWindow : Window
{
    public EntityDialogWindow()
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
