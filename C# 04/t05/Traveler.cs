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

        ///t05
        public string GetLocation()
        {
            return char.ToUpper(currentLocation[0]) + currentLocation.Substring(1);   
            //спочатку беремо перший символ та робим верхній регістор
            //потім беремо залишок через substring, та виводимо все з 1-го
            //та потім через конкатенацію все робимо 
        }
    }
}