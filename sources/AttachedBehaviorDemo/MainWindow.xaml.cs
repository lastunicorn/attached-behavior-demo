using System.Windows;

namespace DustInTheWind.AttachedBehaviorDemo;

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
        // This event handler opens the dialog window and shows the dialog result in the main window.
        // In a real application, consider using a Command instead of an event handler.

        DialogWindow dialog = new()
        {
            Owner = this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        bool? dialogResult = dialog.ShowDialog();

        DialogResult.Text = $"Dialog result: {dialogResult}";
    }
}