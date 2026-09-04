namespace Travelling{
    class Traveler : ICloneable{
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
            if (city == null || city == "")
            {
                throw new ("problem of argument");
            }
            else
            {
                string big_letter = "";
                big_letter = city.ToUpper();
                string complete_str = big_letter[0] + city[1..];

                route.Add(complete_str);
            }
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

        ///t15
        public static bool operator ==(Traveler a, Traveler b)
        {
            if (a is null && b is null)
            {
                return true;
            }
            else if (a is null || b is null)
            {
                return false;
            }
            else
            {
                return a.name == b.name && a.currentLocation == b.currentLocation;
            }
        }

        public static bool operator !=(Traveler a, Traveler b)
        {
            if (a is null && b is null)
            {
                return false;
            }
            else if (a is null || b is null)
            {
                return true;
            }
            else
            {
                return a.name != b.name || a.currentLocation != b.currentLocation;
            }
        }

        public override bool Equals(object obj)
        {
            Traveler other = obj as Traveler;
            if (other == null)
            {
                return false;
            }
            return this.name == other.name && this.currentLocation == other.currentLocation;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(name, currentLocation);
        }

        ///t16
        public object Clone()
        {
            var clone = (Traveler)this.MemberwiseClone();

            if (route is null)
            {
                clone.route = null;
            }
            else
            {
                clone.route = new List<string>(route);
            }
            return clone;
		}
    }
}