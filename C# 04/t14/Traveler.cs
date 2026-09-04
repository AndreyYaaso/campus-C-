namespace Travelling{
    class Traveler{
        private string name;
        private string currentLocation = "";

        private List<string> route = new List<string>();

        public Traveler(string name)
        {
            this.name = name;
        }

        public string GetName()
        {
            return name;
        }

        ///location t05
        public void SetLocation(string location)
        {
            currentLocation = location;
        }

        public string GetLocation()
        {
            // return char.ToUpper(currentLocation[0]) + currentLocation.Substring(1); legacy так называемое
            
            string big_letter = "";
            big_letter = currentLocation.ToUpper();
            string complete_str = big_letter[0] + currentLocation[1..];

            return complete_str;
        }

        ///list rofsl t06
        public void AddCity(string city)
        {
            string big_letter = "";
            big_letter = city.ToUpper();
            string complete_str = big_letter[0] + city[1..];

            route.Add(complete_str);
        }
        public string GetRoute()
        {
            return string.Join(" -> ", route);
        } 

        ///t07
        public override string ToString()
        {
            return ("Traveler: " + GetName() + " | Location: " + GetLocation() + " | Route: "+ GetRoute());
        }
        
        ///t08
        void ClearRoute()
        {
            route.Clear();
        }

        ///t09
        int GetStopCount()
        {
            return route.Count();
        }
        
        ///t10
        bool HasCity(string city)
        {
            string big_letter = "";
            big_letter = city.ToUpper();
            string complete_str = big_letter[0] + city[1..];

            return route.Contains(complete_str);
        }

        ///t11
        void SortRoute()
        {
            route.Sort();
        }

        ///t12
        bool RemoveCity(string city)
        {
            if (route.Remove(city))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        ///t13
        string GetNextStop()
        {
            return route[0];
        }

        ///t14
        public string this[int index] 
        {
            get
            {
                return route[index];
            }
        }
    }
}