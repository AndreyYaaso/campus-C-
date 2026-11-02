using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using gui.Views;
using Travelling;

namespace gui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string removesecond = string.Empty;

        [ObservableProperty]

        private string name = string.Empty;

        [ObservableProperty]
        private string currentCity = string.Empty;

        [ObservableProperty]
        private string distinationCity = string.Empty;

        [ObservableProperty]
        private bool ismapcorrect = false;

        [ObservableProperty]
        private CityGraph map;

        [ObservableProperty]
        private string loadbuttonmap = "Load map (not loaded)";

        [ObservableProperty]
        private string info_data;

        [ObservableProperty]
        private string info_km;

        [ObservableProperty]
        Traveler our_traveler = new Traveler("test");

        [ObservableProperty]
        CityGraph our_graph = new CityGraph();

        [ObservableProperty]
        bool enable_toSave = false;

        [ObservableProperty]
        string loaded_name = string.Empty;
        [ObservableProperty]
        string loaded_current_city = string.Empty;

        [ObservableProperty]
        string loaded_destination = string.Empty;

        [ObservableProperty]
        string loaded_fullInfo = string.Empty;

        [ObservableProperty]
        string loaded_km_info = string.Empty;


        [ObservableProperty]
        string available_cities = "no available now (load file)";

        [ObservableProperty]
        string addPairs = string.Empty;
        [ObservableProperty]
        string addpairsSecond = string.Empty;
        [ObservableProperty]
        int addpairsKm;

        [ObservableProperty]
        string removePairs = string.Empty;

        [ObservableProperty]
        private string errorHandler = string.Empty;

        [ObservableProperty]
        bool isenablechange = false;

        [ObservableProperty]
        private string ourDistant = string.Empty;

        [ObservableProperty]
        private string ourcurrentCity = string.Empty;

        [ObservableProperty]
        private string externalColor = "#ffffff";
        [ObservableProperty]
        private string insideColor = "#808080";
        [ObservableProperty]
        private string borderColor = "#C0C0C0";

        [ObservableProperty]
        private string fontColor = "#000000";

    }
}

