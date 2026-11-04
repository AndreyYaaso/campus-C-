using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SmartTravelPlanner.Views;

public partial class ErrorDialog : Window
{
    private string error;
    public ErrorDialog(string error)
    {

        InitializeComponent();
        MessageText.Text = error;
    }

    private void OnYesClick(object? sender, RoutedEventArgs e)
    {
        Close(true);
    }
}