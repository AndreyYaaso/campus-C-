using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;

using System.IO;
using gui.ViewModels;
using System.Diagnostics;
using Travelling;
using Microsoft.VisualBasic;
using Avalonia.Markup.Xaml;

namespace gui.Views
{

    public partial class MainWindow : Window
    {



        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }
        //load map
        private bool loadedhere = false;
        private async void OnLoadMapClicked(object? sender, RoutedEventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Load Map",
                AllowMultiple = false,
                FileTypeFilter = new[]
                {
                    new FilePickerFileType("public.plain-text") { Patterns = new[] { "*.txt" } },
                }
            });

            if (files is not null && DataContext is MainViewModel MainViewModel)
            {
                MainViewModel.Map = CityGraph.LoadFromFile(files[0].TryGetLocalPath());

                MainViewModel.Ismapcorrect = true;
            }
        }
        //завтра доделаю мне лень
        // private void checkplantoroute()
        // {

        //     if (DataContext is MainViewModel MainViewModel)
        //     {
        //         if (name.Text != null && currentCity.Text != null && loadedhere == true && distinationCity.Text != null)
        //         {
        //             MainViewModel.IsplanReady = true;
        //         }
        //     }
        // }

        private async void Plan_Route_create(object? sender, RoutedEventArgs e)
        {
            Traveler our_traveler = new Traveler(name.Text);
            our_traveler.SetLocation(currentCity.Text);

            if (DataContext is MainViewModel MainViewModel)
            {
                our_traveler.PlanRouteTo(distinationCity.Text, MainViewModel.Map);
                Debug.Write(our_traveler);
            }
        }
    }
}
