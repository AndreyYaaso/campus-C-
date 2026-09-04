namespace Travelling{
    class Traveler{
        private string name;
        private string currentLocation = "";
        public Traveler(string name)
        {
            this.name = name;
        }

        public string GetName()
        {
            return name;
        }

        ///location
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
    }
}

