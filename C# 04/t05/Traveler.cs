namespace Travelling
{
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

        ///location t05
        public void SetLocation(string location)
        {
            location = char.ToUpper(location[0]) + location.Substring(1); 
            //спочатку беремо перший символ та робим верхній регістор
            //потім беремо залишок через substring, та виводимо все з 1-го
            //та потім через конкатенацію все робимо


            //МОЖЕ І НЕ ЛЕГАСІ А, ОВЕРІНЖЕНЕРІНГ ЯКИЙ БУДЕ ТУТ 
            // bool isspace = false;
            // string result = "";
            
            // for (int i = 0; i < location.Length; i++)
            // {
            //     if (char.IsLetter(location[i]) && isspace == false)
            //     {
            //         result += char.ToUpper(location[i]);
            //         isspace = true;
            //     }
            //     else if(isspace == false)
            //     {
            //         continue;
            //     }
            //     else if(!char.IsLetter(location[i]) && !char.IsLetter(location[i-1]))
            //     {
            //         isspace = false;
            //     }
            //     else if(!char.IsLetter(location[i]) && char.IsLetter(location[i-1]))
            //     {
            //         result+=location[i];
            //     }
            //     else if(char.IsLetter(location[i]) && !char.IsLetter(location[i-1]))
            //     {
            //         result+=char.ToUpper(location[i]);
            //     }
            //     else if (isspace == true)
            //     {
            //         result+=location[i];
            //     }
            // }
            // string final_result = "";
            // for(int i = 0;i < result.Length; i++)
            // {
            //     if (i == result.Length - 1 && !char.IsLetter(location[i]))
            //     {
            //         final_result = result.Remove(result.Length - 1);
            //     }
            //     final_result = result;
            // }

            // currentLocation = final_result;

            currentLocation=location;
        }

        public string GetLocation()
        {
            return currentLocation;
        }
    }
}