using System.Windows;
using DustInTheWind.AttachedBehaviorDemo;

namespace AttachedBehaviorDemo;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OpenDialog_Click(object sender, RoutedEventArgs e)
    {
        DialogWindow dialog = new()
        {
            Owner = this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        bool? dialogResult = dialog.ShowDialog();

        DialogResult.Text = $"Dialog result: {dialogResult}";
    }
}