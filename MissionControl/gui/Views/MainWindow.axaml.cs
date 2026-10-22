using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using System.IO;
using gui.ViewModels;
using System.Diagnostics;
using Travelling;
using Microsoft.VisualBasic;
using Avalonia.Markup.Xaml;
using System;

namespace gui.Views
{

    public partial class MainWindow : Window
    {



        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            name.LostFocus += checkplantoroute;
            currentCity.LostFocus += checkplantoroute;
            distinationCity.LostFocus += checkplantoroute;
            LoadedMap.LostFocus += checkplantoroute;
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
                Debug.WriteLine("true");
                loadedhere = true;
                checkplantoroute(null, null);
            }
        }
        public void checkplantoroute(object? sender, RoutedEventArgs e)
        {

            if (DataContext is MainViewModel MainViewModel)
            {
                if (name.Text != null && currentCity.Text != null && loadedhere == true && distinationCity.Text != null)
                {
                    MainViewModel.Info_data = "everything is fine";

                    MainViewModel.Ismapcorrect = true;
                }
                else if (loadedhere != true)
                {
                    MainViewModel.Info_data = "ox";
                }
                else
                {
                    MainViewModel.Info_data = "lack of data";
                }

            }
        }



        //ну вроде победа
        private async void Plan_Route_create(object? sender, RoutedEventArgs e)
        {
            Traveler our_traveler = new Traveler(name.Text);
            our_traveler.SetLocation(currentCity.Text);
            CityGraph test = new CityGraph();
            if (DataContext is MainViewModel MainViewModel)
            {
                string sub = Convert.ToString(our_traveler);
                MainViewModel.Info_data = sub;

                List<string> width_path = new List<string>(MainViewModel.Map.FindShortestPath(currentCity.Text, distinationCity.Text));
                string sub2 = Convert.ToString(MainViewModel.Map.GetPathDistance(width_path));
                MainViewModel.Info_km = sub2;
            }
        }
    }
}
