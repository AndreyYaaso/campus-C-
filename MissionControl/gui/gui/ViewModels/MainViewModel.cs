using CommunityToolkit.Mvvm.ComponentModel;
using Avalonia.Interactivity;
using System.Diagnostics;


namespace gui.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

}
