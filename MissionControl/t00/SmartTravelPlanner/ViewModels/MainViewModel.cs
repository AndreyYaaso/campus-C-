using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartTravelPlanner.Views;
using Travelling;

namespace SmartTravelPlanner.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string removeSecond = string.Empty;

        [ObservableProperty]

        private string name = string.Empty;

        [ObservableProperty]
        private string currentCity = string.Empty;

        [ObservableProperty]
        private string distinationCity = string.Empty;

        [ObservableProperty]
        private bool isMapCorrect = false;

        [ObservableProperty]
        private CityGraph map;

        [ObservableProperty]
        private string loadButtonMap = "Load map (not loaded)";

        [ObservableProperty]
        private string infoData;

        [ObservableProperty]
        private string infoKm;

        [ObservableProperty]
        private Traveler ourTraveler = new Traveler("test");

        [ObservableProperty]
        private CityGraph ourGraph = new CityGraph();

        [ObservableProperty]
        private bool enableToSave = false;

        [ObservableProperty]
        private string loadedName = string.Empty;
        [ObservableProperty]
        private string loadedCurrentCity = string.Empty;

        [ObservableProperty]
        private string loadedDestination = string.Empty;

        [ObservableProperty]
        private string loadedFullInfo = string.Empty;

        [ObservableProperty]
        private string loadedKmInfo = string.Empty;

        [ObservableProperty]
        private bool enableTraveler = false;

        [ObservableProperty]
        private string availableCities = "no available now (load file)";

        [ObservableProperty]
        private string addPairs = string.Empty;
        [ObservableProperty]
        private string addPairsSecond = string.Empty;
        [ObservableProperty]
        private int addPairsKm;

        [ObservableProperty]
        private string removePairs = string.Empty;

        [ObservableProperty]
        private string messageBox = string.Empty;

        [ObservableProperty]
        private bool isEnableChange = false;

        [ObservableProperty]
        private string ourDistant = string.Empty;

        [ObservableProperty]
        private string ourCurrentCity = string.Empty;

        [ObservableProperty]
        private string externalColor = "#ffffff";
        [ObservableProperty]
        private string insideColor = "#808080";
        [ObservableProperty]
        private string borderColor = "#C0C0C0";

        [ObservableProperty]
        private string fontColor = "#000000";

        [ObservableProperty]
        private bool readytoDistination = false;

    }
}

