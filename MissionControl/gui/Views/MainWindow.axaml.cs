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
using Avalonia;

namespace gui.Views
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            // name.TextChanged += checkplantoroute;
            // currentCity.TextChanged += checkplantoroute;
            // distinationCity.TextChanged += checkplantoroute;
            // LoadedMap.LostFocus += checkplantoroute;


            // addPairs.TextChanged += addPairsCity;
            // addpairsSecond.TextChanged += addPairsCity;
            // addpairsKm.TextChanged += addPairsCity;


            // removePairs.TextChanged += removePairsCity;
            // removeSecond.TextChanged += removePairsCity;

        }
        // //ПОФИКСИЛ!
        // private bool loadedhere = false;
        // private bool readytosave = false;
        // private async void OnLoadMapClicked(object? sender, RoutedEventArgs e)
        // {
        //     var topLevel = TopLevel.GetTopLevel(this);

        //     var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        //     {
        //         Title = "Load Map",
        //         AllowMultiple = false,
        //         FileTypeFilter = new[]
        //         {
        //             new FilePickerFileType("public.plain-text") { Patterns = new[] { "*.txt" } },
        //         }
        //     });

        //     // made error here (yes)
        //     if (DataContext is MainViewModel MainViewModel)
        //     {
        //         try
        //         {
        //             if (files.Count > 0)
        //             {
        //                 if (Path.GetExtension(files[0].TryGetLocalPath()) == ".txt")
        //                 {

        //                     MainViewModel.Our_graph = CityGraph.LoadFromFile(files[0].TryGetLocalPath());
        //                     Debug.WriteLine("true");
        //                     MainViewModel.Loadbuttonmap = "Load map (loaded)";
        //                     loadedhere = true;
        //                     checkplantoroute(null, null);
        //                     MainViewModel.Available_cities = MainViewModel.Our_graph.ToString();
        //                     MainViewModel.ErrorHandler = string.Empty;
        //                 }
        //                 else
        //                 {
        //                     MainViewModel.ErrorHandler = "invalid file type!";
        //                     return;

        //                 }

        //             }
        //             else
        //             {
        //                 return;
        //             }
        //         }
        //         //якщо не тот формат
        //         catch (IndexOutOfRangeException)
        //         {
        //             MainViewModel.ErrorHandler = "file corrupted!";
        //         }
        //         catch (Exception)
        //         {
        //             MainViewModel.ErrorHandler = "invalid file";
        //         }
        //     }
        // }


        // //
        // public void checkplantoroute(object? sender, RoutedEventArgs e)
        // {

        //     if (DataContext is MainViewModel MainViewModel)
        //     {

        //         if (!string.IsNullOrWhiteSpace(name.Text) && !string.IsNullOrWhiteSpace(currentCity.Text) && loadedhere == true && !string.IsNullOrWhiteSpace(distinationCity.Text))
        //         {
        //             MainViewModel.Enable_toSave = false;
        //             MainViewModel.Isenablechange = true;

        //             MainViewModel.Ismapcorrect = true;
        //         }
        //         else if (loadedhere == true)
        //         {
        //             MainViewModel.Isenablechange = true;
        //             MainViewModel.ErrorHandler = "map loaded!";
        //             MainViewModel.Ismapcorrect = false;
        //         }
        //         else if (loadedhere != true)
        //         {
        //             MainViewModel.Info_data = "map isn't loaded";
        //             MainViewModel.Ismapcorrect = false;
        //             MainViewModel.Isenablechange = false; ;

        //         }


        //         else
        //         {
        //             MainViewModel.Info_data = "lack of data";
        //             MainViewModel.Ismapcorrect = false;
        //             MainViewModel.Enable_toSave = false;
        //         }
        //     }
        // }



        // // черновик потом переделаю
        // private async void Plan_Route_create(object? sender, RoutedEventArgs e)
        // {
        //     if (DataContext is MainViewModel MainViewModel)
        //     {
        //         try
        //         {
        //             if (!string.IsNullOrEmpty(currentCity.Text) && !string.IsNullOrEmpty(distinationCity.Text))
        //             {
        //                 if (string.IsNullOrEmpty(name.Text) || string.IsNullOrWhiteSpace(name.Text))
        //                 {
        //                     MainViewModel.ErrorHandler = "Empty traveler";
        //                     MainViewModel.Info_data = "error (check bellow)";
        //                     MainViewModel.Info_km = "";
        //                     MainViewModel.Enable_toSave = false;

        //                 }
        //                 else
        //                 {
        //                     MainViewModel.Our_traveler.Setname(name.Text);
        //                     if (string.IsNullOrEmpty(currentCity.Text) || string.IsNullOrWhiteSpace(currentCity.Text))
        //                     {
        //                         MainViewModel.ErrorHandler = "Empty currentCity";
        //                         MainViewModel.Info_data = "error (check bellow)";
        //                         MainViewModel.Info_km = "";
        //                         MainViewModel.Enable_toSave = false;

        //                         return;
        //                     }
        //                     MainViewModel.Our_traveler.SetLocation(currentCity.Text);
        //                     if (string.IsNullOrEmpty(distinationCity.Text) || string.IsNullOrWhiteSpace(distinationCity.Text))
        //                     {
        //                         MainViewModel.ErrorHandler = "Empty destination";
        //                         MainViewModel.Info_data = "error (check bellow)";
        //                         MainViewModel.Info_km = "";
        //                         MainViewModel.Enable_toSave = false;

        //                         return;
        //                     }
        //                     MainViewModel.Our_traveler.PlanRouteTo(distinationCity.Text, MainViewModel.Our_graph);
        //                     string sub = Convert.ToString(MainViewModel.Our_traveler);
        //                     MainViewModel.Info_data = sub;


        //                     //якщо не пусті то інша валідація

        //                     if (!MainViewModel.Our_graph.iscontainscity(currentCity.Text))
        //                     {
        //                         MainViewModel.ErrorHandler = "Currentcity not in map";
        //                         MainViewModel.Info_data = "error (check bellow)";
        //                         MainViewModel.Info_km = "";
        //                         MainViewModel.Enable_toSave = false;

        //                         return;
        //                     }
        //                     if (!MainViewModel.Our_graph.iscontainscity(distinationCity.Text))
        //                     {
        //                         MainViewModel.ErrorHandler = "Destination not in map";
        //                         MainViewModel.Info_data = "error (check bellow)";
        //                         MainViewModel.Info_km = "";
        //                         MainViewModel.Enable_toSave = false;

        //                         return;
        //                     }

        //                     //якщо знайшли:
        //                     var getwidth = MainViewModel.Our_graph.FindShortestPath(currentCity.Text, distinationCity.Text);
        //                     Debug.Write(getwidth);
        //                     if (getwidth == null)
        //                     {
        //                         MainViewModel.ErrorHandler = "no route between cities!";
        //                         MainViewModel.Info_data = "error (check bellow)";
        //                         MainViewModel.Info_km = "";
        //                         MainViewModel.Enable_toSave = false;

        //                         return;
        //                     }


        //                     List<string> width_path = getwidth;
        //                     if (width_path != null && width_path.Count > 0)
        //                     {
        //                         string sub2 = Convert.ToString(MainViewModel.Our_graph.GetPathDistance(width_path));
        //                         MainViewModel.Info_km = sub2;
        //                         MainViewModel.ErrorHandler = "succesful!";
        //                         MainViewModel.Enable_toSave = true;
        //                     }
        //                     else
        //                     {
        //                         MainViewModel.ErrorHandler = "no such city in list";
        //                         MainViewModel.Info_data = "error (check bellow)";
        //                         MainViewModel.Info_km = "";
        //                         MainViewModel.Enable_toSave = false;

        //                         return;
        //                     }
        //                 }

        //             }
        //         }
        //         catch (Exception)
        //         {
        //             MainViewModel.ErrorHandler = "Destination not reachable";
        //             MainViewModel.Info_data = "error (check bellow)";
        //         }
        //     }
        // }



        // private async void SaveInfo(object? sender, RoutedEventArgs e)
        // {
        //     if (DataContext is MainViewModel MainViewModel)
        //     {
        //         {
        //             var topLevel = TopLevel.GetTopLevel(this);


        //             // Start async operation to open the dialog.
        //             var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        //             {
        //                 Title = "Save Text File",
        //                 FileTypeChoices = new[]
        //                 {
        //                     new FilePickerFileType("Json") { Patterns = new[] { "*.json" } },
        //                 },
        //                 SuggestedFileName = "Traveler"
        //             });


        //             if (file is not null)
        //             {
        //                 if (string.IsNullOrEmpty(name.Text) || string.IsNullOrWhiteSpace(name.Text))
        //                 {
        //                     MainViewModel.ErrorHandler = "Empty traveler";
        //                     MainViewModel.Info_data = "error (check bellow)";
        //                 }
        //                 else
        //                 {
        //                     MainViewModel.Our_traveler.Setname(name.Text);
        //                     if (string.IsNullOrEmpty(currentCity.Text) || string.IsNullOrWhiteSpace(currentCity.Text))
        //                     {
        //                         MainViewModel.ErrorHandler = "Empty currentCity";
        //                         MainViewModel.Info_data = "error (check bellow)";
        //                         return;
        //                     }
        //                     MainViewModel.Our_traveler.SetLocation(currentCity.Text);
        //                     if (string.IsNullOrEmpty(distinationCity.Text) || string.IsNullOrWhiteSpace(distinationCity.Text))
        //                     {
        //                         MainViewModel.ErrorHandler = "Empty destination";
        //                         MainViewModel.Info_data = "error (check bellow)";
        //                         return;
        //                     }

        //                     Uri myUri = new(Convert.ToString(file.Path));
        //                     Debug.Write(myUri.AbsolutePath);
        //                     MainViewModel.Our_traveler.SaveToFile(myUri.AbsolutePath);

        //                 }
        //             }
        //         }
        //     }
        // }
        // private async void LoadInfo(object? sender, RoutedEventArgs e)
        // {
        //     var topLevel = TopLevel.GetTopLevel(this);

        //     var file = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        //     {
        //         Title = "Load json",
        //         AllowMultiple = false,
        //         FileTypeFilter = new[]
        //         {
        //             new FilePickerFileType("json") { Patterns = new[] { "*.json" } },
        //         }
        //     });

        //     if (DataContext is MainViewModel MainViewModel)
        //     {
        //         try
        //         {
        //             if (file.Count > 0)
        //             {
        //                 if (Path.GetExtension(file[0].TryGetLocalPath()) == ".json")
        //                 {
        //                     Debug.Write(file[0].TryGetLocalPath());
        //                     var test = Traveler.LoadFromFile(file[0].TryGetLocalPath());
        //                     MainViewModel.Our_traveler = test;
        //                     MainViewModel.Loaded_name = MainViewModel.Our_traveler.GetName();
        //                     MainViewModel.Loaded_current_city = MainViewModel.Our_traveler.GetLocation();
        //                     MainViewModel.Loaded_destination = MainViewModel.Our_traveler.GetRouteTo();



        //                     MainViewModel.Info_data = MainViewModel.Our_traveler.GetTravelSummary();

        //                     Debug.Write(MainViewModel.Our_traveler.getRouteList());

        //                     MainViewModel.Info_km = "no info about it";
        //                     MainViewModel.ErrorHandler = string.Empty;
        //                 }
        //                 else
        //                 {
        //                     MainViewModel.ErrorHandler = "Invalid .json file during loading";
        //                     MainViewModel.Loaded_name = string.Empty;
        //                     MainViewModel.Loaded_current_city = string.Empty;
        //                     MainViewModel.Loaded_destination = string.Empty;
        //                 }
        //             }
        //             else
        //             {
        //                 MainViewModel.Loaded_name = string.Empty;
        //                 MainViewModel.Loaded_current_city = string.Empty;
        //                 MainViewModel.Loaded_destination = string.Empty;
        //                 return;
        //             }
        //         }
        //         catch (Exception)
        //         {
        //             MainViewModel.ErrorHandler = "Invalid .json file during loading";
        //             MainViewModel.Loaded_name = string.Empty;
        //             MainViewModel.Loaded_current_city = string.Empty;
        //             MainViewModel.Loaded_destination = string.Empty;
        //         }
        //     }
        // }

        // //тут еще сделать
        // private async void addPairsCity(object? sender, RoutedEventArgs e)
        // {
        //     if (DataContext is MainViewModel MainViewModel)
        //     {
        //         if (MainViewModel.Isenablechange == false)
        //         {
        //             MainViewModel.ErrorHandler = "Map not loaded!";
        //             return;
        //         }


        //         if (string.IsNullOrEmpty(addPairs.Text) || string.IsNullOrWhiteSpace(addPairs.Text))
        //         {
        //             MainViewModel.ErrorHandler = "no first city";
        //             return;
        //         }
        //         if (string.IsNullOrEmpty(addpairsSecond.Text) || string.IsNullOrWhiteSpace(addpairsSecond.Text))
        //         {
        //             MainViewModel.ErrorHandler = "no second city";
        //             return;
        //         }

        //         if (int.TryParse(addpairsKm.Text, out int C))
        //         {
        //             if (C < 0)
        //             {
        //                 MainViewModel.ErrorHandler = "invalid data";
        //                 return;
        //             }
        //             if (MainViewModel.Our_graph.addelement(addPairs.Text, addpairsSecond.Text, C))
        //             {
        //                 MainViewModel.Available_cities = MainViewModel.Our_graph.ToString();
        //                 MainViewModel.ErrorHandler = string.Empty;
        //                 MainViewModel.Enable_toSave = false;


        //             }
        //             else
        //             {
        //                 MainViewModel.ErrorHandler = "invalid data";
        //                 return;
        //             }
        //         }
        //         else
        //         {
        //             MainViewModel.ErrorHandler = "no distant!";
        //             return;
        //         }
        //     }
        // }

        // //тут еще сделать 
        // private async void removePairsCity(object? sender, RoutedEventArgs e)
        // {
        //     if (DataContext is MainViewModel MainViewModel)
        //     {
        //         if (MainViewModel.Isenablechange == false)
        //         {
        //             MainViewModel.ErrorHandler = "Map not loaded!";
        //             return;
        //         }


        //         if (string.IsNullOrEmpty(removePairs.Text) || string.IsNullOrWhiteSpace(removePairs.Text))
        //         {
        //             MainViewModel.ErrorHandler = "no first city (add)";
        //             return;
        //         }
        //         if (string.IsNullOrEmpty(removeSecond.Text) || string.IsNullOrWhiteSpace(removeSecond.Text))
        //         {
        //             MainViewModel.ErrorHandler = "no second city(ad))";
        //             return;
        //         }

        //         if (MainViewModel.Our_graph.removeelement(removePairs.Text, removeSecond.Text))
        //         {
        //             MainViewModel.Available_cities = MainViewModel.Our_graph.ToString();
        //             MainViewModel.ErrorHandler = string.Empty;
        //             MainViewModel.Enable_toSave = false;
        //         }
        //         else
        //         {
        //             MainViewModel.ErrorHandler = "invalid data";
        //         }
        //     }
        // }

        // private async void Clear_Route(object? sender, RoutedEventArgs e)
        // {
        //     if (DataContext is MainViewModel MainViewModel)
        //     {
        //         MainViewModel.Our_traveler = new Traveler(null);
        //         name.Text = string.Empty;
        //         currentCity.Text = string.Empty;
        //         distinationCity.Text = string.Empty;
        //         MainViewModel.Our_graph = new CityGraph();
        //         MainViewModel.Info_data = string.Empty;
        //         MainViewModel.Info_km = string.Empty;
        //         loadedhere = false;
        //         MainViewModel.Loadbuttonmap = "Load map (not loaded)";


        //         MainViewModel.Isenablechange = false;
        //         MainViewModel.Ismapcorrect = false;

        //         addPairs.Text = string.Empty;
        //         addpairsSecond.Text = string.Empty;
        //         addpairsKm.Text = string.Empty;

        //         removePairs.Text = string.Empty;
        //         removeSecond.Text = string.Empty;
        //         MainViewModel.ErrorHandler = "data was cleared";
        //         MainViewModel.Enable_toSave = false;


        //     }
        // }


        // private async void exit(object? sender, RoutedEventArgs e)
        // {
        //     Environment.Exit(0);
        // }
    }
}