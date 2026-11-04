using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.Generic;
using System.IO;
using SmartTravelPlanner.ViewModels;
using System.Diagnostics;
using Travelling;
using Microsoft.VisualBasic;
using Avalonia.Markup.Xaml;
using System;
using Avalonia.Media.Imaging;
using Avalonia;
using System.Threading;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using SmartTravelPlanner.Views;
using SkiaSharp;

namespace SmartTravelPlanner.Views
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            name.TextChanged += CheckPlanToRoute;
            currentCity.TextChanged += CheckPlanToRoute;
            distinationCity.TextChanged += CheckPlanToRoute;
            LoadedMap.LostFocus += CheckPlanToRoute;





            // addPairs.TextChanged += AddPairsCity;
            // AddPairsSecond.TextChanged += AddPairsCity;
            // AddPairsKm.TextChanged += AddPairsCity;


            // removePairs.TextChanged += RemovePairsCity;
            // RemoveSecond.TextChanged += RemovePairsCity;

        }

        // private async void SetTheme(object? sender, RoutedEventArgs e)
        // {

        // }

        //ПОФИКСИЛ!
        private async void SetWhite(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {
                MainViewModel.ExternalColor = "#ffffff";
                MainViewModel.InsideColor = "#808080";
                MainViewModel.BorderColor = "#C0C0C0";
                MainViewModel.FontColor = "#000000";

            }
        }
        private async void SetDark(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {
                MainViewModel.ExternalColor = "#808080";
                MainViewModel.InsideColor = "#1A1A1A";
                MainViewModel.BorderColor = "#333333";
                MainViewModel.FontColor = "#ffffff";
            }
        }
        private async void SetRed(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {
                MainViewModel.ExternalColor = "#E26E6E";
                MainViewModel.InsideColor = "#B53131";
                MainViewModel.BorderColor = "#6E1B1B";
                MainViewModel.FontColor = "#ffffff";

            }
        }
        private async void SetBlue(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {
                MainViewModel.ExternalColor = "#4B54DC";
                MainViewModel.InsideColor = "#2A2CB0";
                MainViewModel.BorderColor = "#24268d";
                MainViewModel.FontColor = "#ffffff";
            }
        }


        private bool loadedHere = false;
        private bool readyToSave = false;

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

            // made error here (yes)
            if (DataContext is MainViewModel MainViewModel)
            {
                try
                {
                    if (files.Count > 0)
                    {
                        if (Path.GetExtension(files[0].TryGetLocalPath()) == ".txt")
                        {
                            MainViewModel.OurGraph = CityGraph.LoadFromFile(files[0].TryGetLocalPath());
                            Debug.WriteLine("truwefwefe");
                            MainViewModel.LoadButtonMap = "Load map (loaded)";
                            MainViewModel.MessageBox = "Map loaded!";

                            CheckPlanToRoute(null, null);
                            MainViewModel.AvailableCities = MainViewModel.OurGraph.ToString();
                            MainViewModel.MessageBox = string.Empty;
                            MainViewModel.MessageBox = "Map loaded!";
                            loadedHere = true;


                        }
                        else
                        {
                            MainViewModel.MessageBox = "invalid file type!";
                            var dialog = new ErrorDialog(MainViewModel.MessageBox);
                            var result = await dialog.ShowDialog<bool>(this);
                            return;

                        }

                    }
                    else
                    {
                        return;
                    }
                }
                //якщо не тот формат
                catch (IndexOutOfRangeException)
                {
                    MainViewModel.MessageBox = "file corrupted!";
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);
                }
                catch (Exception)
                {
                    MainViewModel.MessageBox = "invalid file";
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);
                }
            }
        }


        //
        public void CheckPlanToRoute(object? sender, RoutedEventArgs e)
        {

            if (DataContext is MainViewModel MainViewModel)
            {

                if (!string.IsNullOrWhiteSpace(name.Text) && !string.IsNullOrWhiteSpace(currentCity.Text))
                {
                    MainViewModel.EnableTraveler = true;
                }
                else
                {
                    MainViewModel.EnableTraveler = false;
                }

                if (loadedHere == true)
                {
                    MainViewModel.IsEnableChange = true;
                }
                else
                {
                    MainViewModel.IsEnableChange = false;
                }

                if (!string.IsNullOrWhiteSpace(name.Text) && !string.IsNullOrWhiteSpace(currentCity.Text) && readyToSave)
                {
                    MainViewModel.ReadytoDistination = true;
                }
                else
                {
                    MainViewModel.ReadytoDistination = false;
                }

                if (!string.IsNullOrWhiteSpace(name.Text) && !string.IsNullOrWhiteSpace(currentCity.Text) && !string.IsNullOrWhiteSpace(distinationCity.Text) && loadedHere && readyToSave == true)
                {
                    MainViewModel.IsMapCorrect = true;
                }
                else
                {
                    MainViewModel.IsMapCorrect = false;

                }

            }
        }

        private async void TravelerCreate(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {

                if (!string.IsNullOrEmpty(currentCity.Text))
                {
                    if (string.IsNullOrEmpty(name.Text) || string.IsNullOrWhiteSpace(name.Text))
                    {
                        MainViewModel.MessageBox = "Empty traveler";
                        MainViewModel.InfoKm = "";
                        MainViewModel.EnableToSave = false;
                        MainViewModel.EnableTraveler = false;
                        var dialog = new ErrorDialog(MainViewModel.MessageBox);
                        var result = await dialog.ShowDialog<bool>(this);
                    }
                    else
                    {
                        MainViewModel.OurTraveler.Setname(name.Text);
                        if (string.IsNullOrEmpty(currentCity.Text) || string.IsNullOrWhiteSpace(currentCity.Text))
                        {
                            MainViewModel.MessageBox = "Empty currentCity";
                            MainViewModel.InfoKm = "";
                            MainViewModel.EnableToSave = false;
                            MainViewModel.EnableTraveler = false;
                            var dialog = new ErrorDialog(MainViewModel.MessageBox);
                            var result = await dialog.ShowDialog<bool>(this);


                            return;
                        }
                        MainViewModel.OurTraveler.SetLocation(currentCity.Text);
                        MainViewModel.MessageBox = "Traveler created!";

                        string sub = Convert.ToString(MainViewModel.OurTraveler.GetName());
                        sub = "Name: " + char.ToUpper(sub[0]) + sub.Substring(1);

                        MainViewModel.InfoData = sub;

                        string sub3 = Convert.ToString(MainViewModel.OurTraveler.GetLocation());
                        sub3 = "CurrentCity: " + sub3;
                        MainViewModel.OurCurrentCity = sub3;
                        readyToSave = true;
                        Debug.Write(readyToSave);
                        CheckPlanToRoute(null, null);
                    }
                }
                else
                {
                    MainViewModel.MessageBox = "empty name!";
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);

                }
            }
        }



        // черновик потом переделаю
        private async void RouteCreate(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {
                try
                {
                    if (!string.IsNullOrEmpty(distinationCity.Text))
                    {
                        if (string.IsNullOrEmpty(name.Text) || string.IsNullOrWhiteSpace(name.Text))
                        {
                            MainViewModel.MessageBox = "Empty traveler";
                            MainViewModel.InfoKm = "";
                            MainViewModel.EnableToSave = false;
                            var dialog = new ErrorDialog(MainViewModel.MessageBox);
                            var result = await dialog.ShowDialog<bool>(this);

                        }
                        else
                        {
                            if (string.IsNullOrEmpty(currentCity.Text) || string.IsNullOrWhiteSpace(currentCity.Text))
                            {
                                MainViewModel.MessageBox = "Empty currentCity";
                                MainViewModel.InfoKm = "";
                                MainViewModel.EnableToSave = false;
                                var dialog = new ErrorDialog(MainViewModel.MessageBox);
                                var result = await dialog.ShowDialog<bool>(this);

                                return;
                            }
                            if (string.IsNullOrEmpty(distinationCity.Text) || string.IsNullOrWhiteSpace(distinationCity.Text))
                            {
                                MainViewModel.MessageBox = "Empty destination";
                                MainViewModel.InfoKm = "";
                                MainViewModel.EnableToSave = false;
                                var dialog = new ErrorDialog(MainViewModel.MessageBox);
                                var result = await dialog.ShowDialog<bool>(this);

                                return;
                            }
                            MainViewModel.OurTraveler.PlanRouteTo(distinationCity.Text, MainViewModel.OurGraph);
                            string sub = Convert.ToString(MainViewModel.OurTraveler.GetName());
                            sub = "Name: " + char.ToUpper(sub[0]) + sub.Substring(1);

                            MainViewModel.InfoData = sub;

                            string sub3 = Convert.ToString(MainViewModel.OurTraveler.GetLocation());
                            sub3 = "CurrentCity: " + sub3;
                            MainViewModel.OurCurrentCity = sub3;

                            string sub5 = Convert.ToString(MainViewModel.OurTraveler.GetRoute());
                            sub5 = "Full Route: \n" + sub5;
                            MainViewModel.OurDistant = sub5;

                            //якщо не пусті то інша валідація

                            if (!MainViewModel.OurGraph.iscontainscity(currentCity.Text))
                            {
                                MainViewModel.MessageBox = "Currentcity not in map";
                                MainViewModel.InfoKm = "";
                                MainViewModel.EnableToSave = false;
                                var dialog = new ErrorDialog(MainViewModel.MessageBox);
                                var result = await dialog.ShowDialog<bool>(this);

                                return;
                            }
                            if (!MainViewModel.OurGraph.iscontainscity(distinationCity.Text))
                            {
                                MainViewModel.MessageBox = "Destination not in map";
                                MainViewModel.InfoKm = "";
                                MainViewModel.EnableToSave = false;
                                var dialog = new ErrorDialog(MainViewModel.MessageBox);
                                var result = await dialog.ShowDialog<bool>(this);


                                return;
                            }

                            //якщо знайшли:
                            var getwidth = MainViewModel.OurGraph.FindShortestPath(currentCity.Text, distinationCity.Text);
                            Debug.Write(getwidth);
                            if (getwidth == null)
                            {
                                MainViewModel.MessageBox = "no route between cities!";
                                MainViewModel.InfoKm = "";
                                MainViewModel.OurDistant = "";
                                MainViewModel.EnableToSave = false;
                                var dialog = new ErrorDialog(MainViewModel.MessageBox);
                                var result = await dialog.ShowDialog<bool>(this);

                                return;
                            }


                            List<string> width_path = getwidth;
                            if (width_path != null && width_path.Count > 0)
                            {
                                string sub2 = Convert.ToString(MainViewModel.OurGraph.GetPathDistance(width_path));
                                sub2 = "Full Km: " + sub2;
                                MainViewModel.InfoKm = sub2;
                                MainViewModel.MessageBox = "succesful!";
                                MainViewModel.EnableToSave = true;
                            }
                            else
                            {
                                MainViewModel.MessageBox = "no such city in list";
                                MainViewModel.InfoData = "error (check bellow)";
                                MainViewModel.InfoKm = "";
                                MainViewModel.EnableToSave = false;
                                var dialog = new ErrorDialog(MainViewModel.MessageBox);
                                var result = await dialog.ShowDialog<bool>(this);

                                return;
                            }
                        }

                    }
                    else
                    {
                        MainViewModel.MessageBox = "empty current city!";
                        var dialog = new ErrorDialog(MainViewModel.MessageBox);
                        var result = await dialog.ShowDialog<bool>(this);


                    }
                }
                catch (Exception)
                {
                    MainViewModel.MessageBox = "Destination not reachable";
                    MainViewModel.InfoData = "error (check bellow)";
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);
                }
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
                        if (string.IsNullOrEmpty(name.Text) || string.IsNullOrWhiteSpace(name.Text))
                        {
                            MainViewModel.MessageBox = "Empty traveler";
                            MainViewModel.InfoData = "error (check bellow)";
                            var dialog = new ErrorDialog(MainViewModel.MessageBox);
                            var result = await dialog.ShowDialog<bool>(this);
                        }
                        else
                        {
                            MainViewModel.OurTraveler.Setname(name.Text);
                            if (string.IsNullOrEmpty(currentCity.Text) || string.IsNullOrWhiteSpace(currentCity.Text))
                            {
                                MainViewModel.MessageBox = "Empty currentCity";
                                MainViewModel.InfoData = "error (check bellow)";
                                var dialog = new ErrorDialog(MainViewModel.MessageBox);
                                var result = await dialog.ShowDialog<bool>(this);
                                return;
                            }
                            MainViewModel.OurTraveler.SetLocation(currentCity.Text);
                            if (string.IsNullOrEmpty(distinationCity.Text) || string.IsNullOrWhiteSpace(distinationCity.Text))
                            {
                                MainViewModel.MessageBox = "Empty destination";
                                MainViewModel.InfoData = "error (check bellow)";
                                var dialog = new ErrorDialog(MainViewModel.MessageBox);
                                var result = await dialog.ShowDialog<bool>(this);
                                return;
                            }

                            try
                            {
                                Uri myUri = new(Convert.ToString(file.Path));
                                Debug.Write(myUri.AbsolutePath);
                                MainViewModel.OurTraveler.SaveToFile(myUri.AbsolutePath);
                                MainViewModel.MessageBox = "saved!";
                            }
                            catch (Exception)
                            {
                                MainViewModel.MessageBox = "problem with file!";
                                var dialog = new ErrorDialog(MainViewModel.MessageBox);
                                var result = await dialog.ShowDialog<bool>(this);
                            }


                        }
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

            if (DataContext is MainViewModel MainViewModel)
            {
                try
                {
                    if (file.Count > 0)
                    {
                        if (Path.GetExtension(file[0].TryGetLocalPath()) == ".json")
                        {
                            Debug.Write(file[0].TryGetLocalPath());
                            var test = Traveler.LoadFromFile(file[0].TryGetLocalPath());
                            MainViewModel.OurTraveler = test;

                            string sub = Convert.ToString(MainViewModel.OurTraveler.GetName());
                            MainViewModel.LoadedName = sub;

                            sub = "name: " + sub;
                            MainViewModel.InfoData = sub;


                            string sub3 = Convert.ToString(MainViewModel.OurTraveler.GetLocation());
                            MainViewModel.LoadedCurrentCity = sub3;
                            sub3 = "CurrentCity: " + sub3;
                            MainViewModel.OurCurrentCity = sub3;

                            string sub5 = Convert.ToString(MainViewModel.OurTraveler.GetRoute());
                            MainViewModel.LoadedDestination = Convert.ToString(MainViewModel.OurTraveler.GetRouteTo()); ;
                            sub5 = "Full Route: \n" + sub5;
                            MainViewModel.OurDistant = sub5;



                            // MainViewModel.InfoData = MainViewModel.OurTraveler.GetTravelSummary();

                            Debug.Write(MainViewModel.OurTraveler.getRouteList());

                            MainViewModel.InfoKm = "no info about it";
                            MainViewModel.MessageBox = "Succesfully loaded!";
                        }
                        else
                        {
                            MainViewModel.MessageBox = "Invalid .json file during loading";
                            MainViewModel.LoadedName = string.Empty;
                            MainViewModel.LoadedCurrentCity = string.Empty;
                            MainViewModel.LoadedDestination = string.Empty;
                            var dialog = new ErrorDialog(MainViewModel.MessageBox);
                            var result = await dialog.ShowDialog<bool>(this);
                        }
                    }
                    else
                    {
                        MainViewModel.LoadedName = string.Empty;
                        MainViewModel.LoadedCurrentCity = string.Empty;
                        MainViewModel.LoadedDestination = string.Empty;
                        return;
                    }
                }
                catch (Exception)
                {
                    MainViewModel.MessageBox = "Invalid .json file during loading";
                    MainViewModel.LoadedFullInfo = string.Empty;
                    MainViewModel.LoadedCurrentCity = string.Empty;
                    MainViewModel.LoadedDestination = string.Empty;
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);
                }
            }
        }

        //тут еще сделать
        private async void AddPairsCity(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {
                if (MainViewModel.IsEnableChange == false)
                {
                    MainViewModel.MessageBox = "Map not loaded!";
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);
                    return;
                }


                if (string.IsNullOrEmpty(addPairs.Text) || string.IsNullOrWhiteSpace(addPairs.Text))
                {
                    MainViewModel.MessageBox = "no first city";
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);
                    return;
                }
                if (string.IsNullOrEmpty(AddPairsSecond.Text) || string.IsNullOrWhiteSpace(AddPairsSecond.Text))
                {
                    MainViewModel.MessageBox = "no second city";
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);
                    return;
                }

                if (int.TryParse(AddPairsKm.Text, out int C))
                {
                    if (C < 0)
                    {
                        MainViewModel.MessageBox = "invalid data";
                        var dialog = new ErrorDialog(MainViewModel.MessageBox);
                        var result = await dialog.ShowDialog<bool>(this);
                        return;
                    }
                    if (MainViewModel.OurGraph.addelement(addPairs.Text, AddPairsSecond.Text, C))
                    {
                        MainViewModel.AvailableCities = MainViewModel.OurGraph.ToString();
                        MainViewModel.MessageBox = "pairs addded!";
                        MainViewModel.EnableToSave = false;


                    }
                    else
                    {
                        MainViewModel.MessageBox = "invalid data";
                        var dialog = new ErrorDialog(MainViewModel.MessageBox);
                        var result = await dialog.ShowDialog<bool>(this);
                        return;
                    }
                }
                else
                {
                    MainViewModel.MessageBox = "no distant!";
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);
                    return;
                }
            }
        }

        //тут еще сделать 
        private async void RemovePairsCity(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {
                if (MainViewModel.IsEnableChange == false)
                {
                    MainViewModel.MessageBox = "Map not loaded!";
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);
                    return;
                }


                if (string.IsNullOrEmpty(addPairs.Text) || string.IsNullOrWhiteSpace(addPairs.Text))
                {
                    MainViewModel.MessageBox = "no first city (add)";
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);
                    return;
                }
                if (string.IsNullOrEmpty(AddPairsSecond.Text) || string.IsNullOrWhiteSpace(AddPairsSecond.Text))
                {
                    MainViewModel.MessageBox = "no second city(add)";
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);
                    return;
                }

                if (MainViewModel.OurGraph.removeelement(addPairs.Text, AddPairsSecond.Text))
                {
                    MainViewModel.AvailableCities = MainViewModel.OurGraph.ToString();
                    MainViewModel.MessageBox = "pairs removed!";
                    MainViewModel.EnableToSave = false;

                }
                else
                {
                    MainViewModel.MessageBox = "invalid data";
                    var dialog = new ErrorDialog(MainViewModel.MessageBox);
                    var result = await dialog.ShowDialog<bool>(this);
                }
            }
        }

        private async void ClearRoute(object? sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel MainViewModel)
            {
                MainViewModel.OurTraveler = new Traveler(null);
                name.Text = string.Empty;
                currentCity.Text = string.Empty;
                distinationCity.Text = string.Empty;
                MainViewModel.InfoData = string.Empty;
                MainViewModel.InfoKm = string.Empty;

                MainViewModel.OurCurrentCity = string.Empty;
                MainViewModel.OurDistant = string.Empty;

                readyToSave = false;
                CheckPlanToRoute(null, null);

                MainViewModel.IsEnableChange = false;

                addPairs.Text = string.Empty;
                AddPairsSecond.Text = string.Empty;
                AddPairsKm.Text = string.Empty;

                // removePairs.Text = string.Empty;
                // RemoveSecond.Text = string.Empty;
                MainViewModel.MessageBox = "data was cleared";
                MainViewModel.EnableToSave = false;


            }
        }

        protected override void OnClosed(EventArgs e)
        {

            name.TextChanged -= CheckPlanToRoute;
            currentCity.TextChanged -= CheckPlanToRoute;
            distinationCity.TextChanged -= CheckPlanToRoute;
            LoadedMap.LostFocus -= CheckPlanToRoute;
            base.OnClosed(e);
        }


        private async void Exit(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}