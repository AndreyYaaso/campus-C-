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
using Avalonia.Media.Imaging;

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
            // addPairs.LostFocus += checkplantoroute;
            // addpairsSecond.LostFocus += checkplantoroute;
            // addpairsKm.LostFocus += checkplantoroute;
            // removePairs.LostFocus += checkplantoroute;

        }
        //ПОФИКСИЛ!
        private bool loadedhere = false;
        private async void OnLoadMapClicked(object? sender, RoutedEventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);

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
                MainViewModel.Our_graph = CityGraph.LoadFromFile(files[0].TryGetLocalPath());
                Debug.WriteLine("true");
                MainViewModel.Loadbuttonmap = "Load map (loaded)";
                loadedhere = true;
                checkplantoroute(null, null);
                MainViewModel.Available_cities = MainViewModel.Our_graph.ToString();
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
                    MainViewModel.Enable_toSave = true;

                }
                else if (loadedhere != true)
                {
                    MainViewModel.Info_data = "map isn't loaded";
                }
                else
                {
                    MainViewModel.Info_data = "lack of data";
                }

            }
        }



        // фиксить снова
        private async void Plan_Route_create(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {
                List<string> width_path = new List<string>(MainViewModel.Our_graph.FindShortestPath(currentCity.Text, distinationCity.Text));
                string sub2 = Convert.ToString(MainViewModel.Our_graph.GetPathDistance(width_path));
                MainViewModel.Info_km = sub2;

                MainViewModel.Our_traveler.Setname(name.Text);
                MainViewModel.Our_traveler.SetLocation(currentCity.Text);

                MainViewModel.Our_traveler.PlanRouteTo(distinationCity.Text, MainViewModel.Our_graph);
                string sub = Convert.ToString(MainViewModel.Our_traveler);
                MainViewModel.Info_data = sub;

            }
        }

        private async void SaveInfo(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {
                {
                    var topLevel = TopLevel.GetTopLevel(this);

                    // Start async operation to open the dialog.
                    var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
                    {
                        Title = "Save Text File",
                        FileTypeChoices = new[]
                        {
                            new FilePickerFileType("Json") { Patterns = new[] { "*.json" } },
                        },
                        SuggestedFileName = "Traveler"
                    });

                    if (file is not null)
                    {
                        Uri myUri = new(Convert.ToString(file.Path));
                        Debug.Write(myUri.AbsolutePath);
                        MainViewModel.Our_traveler.SaveToFile(myUri.AbsolutePath);
                    }
                }
            }
        }
        private async void LoadInfo(object? sender, RoutedEventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);

            var file = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Load json",
                AllowMultiple = false,
                FileTypeFilter = new[]
                {
                    new FilePickerFileType("json") { Patterns = new[] { "*.json" } },
                }
            });
            if (file is not null && DataContext is MainViewModel MainViewModel)
            {
                Debug.Write(file[0].TryGetLocalPath());
                var test = Traveler.LoadFromFile(file[0].TryGetLocalPath());
                MainViewModel.Our_traveler = test;
                MainViewModel.Loaded_name = MainViewModel.Our_traveler.GetName();
                MainViewModel.Loaded_current_city = MainViewModel.Our_traveler.GetLocation();
                MainViewModel.Loaded_destination = MainViewModel.Our_traveler.GetRouteTo();


                MainViewModel.Info_data = MainViewModel.Our_traveler.GetTravelSummary();

                Debug.Write(MainViewModel.Our_traveler.getRouteList());

                MainViewModel.Info_km = "no info about it";
            }
        }
        private async void addPairsCity(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {
                if (int.TryParse(addpairsKm.Text, out int C))
                {
                    MainViewModel.Our_graph.addelement(addPairs.Text, addpairsSecond.Text, C);
                    MainViewModel.Available_cities = MainViewModel.Our_graph.ToString();
                }
            }
        }


        private async void removePairsCity(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {
                if (int.TryParse(addpairsKm.Text, out int C))
                {
                    MainViewModel.Our_graph.removeelement(removePairs.Text, removeSecond.Text);
                    MainViewModel.Available_cities = MainViewModel.Our_graph.ToString();
                }
            }
        }
    }
}