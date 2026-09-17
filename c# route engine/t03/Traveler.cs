namespace Travelling
{
    public class Traveler
    {
        private string name;
        private string currentLocation = "";

        private RouteManager<string> routeManager = new RouteManager<string>();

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
            location = char.ToUpper(location[0]) + location.Substring(1);
            //спочатку беремо перший символ та робим верхній регістор
            //потім беремо залишок через substring, та виводимо все з 1-го
            //та потім через конкатенацію все робимо
            currentLocation = location;
        }

        public string GetLocation()
        {
            return currentLocation;
        }

        ///list rofsl t06
        public void AddCity(string city)
        {
            if (city == "" || city is null)
            {
                throw new ArgumentException("wrong data");
            }
            else
            {
                routeManager.AddItem(city);
            }
        }

        public string GetRoute()
        {
            return routeManager.ToString();
        }

        ///t08
        public void ClearRoute()
        {
            routeManager.Clear();
        }

        ///t09
        public int GetStopCount()
        {
            return routeManager.Count;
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
            return !(a == b); ///спочатку дублявав, але тут можно зробити легше 
        }

        public override bool Equals(object? obj)
        {
            Traveler? other = obj as Traveler;
            if (other is null)
            {
                return false;
            }
            return this.name == other.name && this.currentLocation == other.currentLocation;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(name, currentLocation);
        }

        static void Main()
        {
            Traveler traveler = new Traveler("Alice");

            traveler.AddCity("Berlin");

            traveler.AddCity("Paris");

            // Output: Berlin -> Paris

            Console.WriteLine(traveler.GetRoute());
            traveler.ClearRoute();
            Console.WriteLine("ocistka");
            Console.WriteLine(traveler.GetRoute());

        }

    }
}