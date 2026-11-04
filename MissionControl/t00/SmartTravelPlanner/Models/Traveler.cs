using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;

using System.Collections.Generic;
using System;
using System.IO;


namespace Travelling
{
    public class onelinemassiveconverter : JsonConverter<List<string>>
    {

        public override List<string> Read(
               ref Utf8JsonReader reader,
               Type typeToConvert,
               JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartArray)
            {
                throw new JsonException();
            }

            var value = new List<string>();

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray)
                {
                    return value;
                }

                if (reader.TokenType != JsonTokenType.String)
                {
                    throw new JsonException();
                }

                value.Add(reader.GetString());
            }

            throw new JsonException();
        }

        public override void Write(Utf8JsonWriter writer, List<string> value, JsonSerializerOptions options)
        {

            string jsonString = JsonSerializer.Serialize(value);

            string result = jsonString.Replace(",", ", ");

            writer.WriteRawValue(result);

        }
    }

    public class Traveler : ICloneable
    {
        [JsonPropertyName("name")]
        [JsonInclude]
        private string name;

        [JsonPropertyName("currentLocation")]
        [JsonInclude]

        private string currentLocation;

        [JsonPropertyName("route")]
        [JsonConverter(typeof(onelinemassiveconverter))]
        [JsonInclude]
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

        public void Setname(string name)
        {
            this.name = name;
        }
        public void SetLocation(string location)
        {
            if (string.IsNullOrEmpty(location))
            {
                location = null;
                currentLocation = location;
            }
            else
            {
                location = char.ToUpper(location[0]) + location.Substring(1);
                //спочатку беремо перший символ та робим верхній регістор
                //потім беремо залишок через substring, та виводимо все з 1-го
                //та потім через конкатенацію все робимо
                currentLocation = location;
            }
        }

        public string GetLocation()
        {
            return currentLocation;
        }

        public List<string> getRouteList()
        {
            return route;
        }
        public string GetRouteTo()
        {
            return route[(route.Count) - 1];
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
                route.Add(char.ToUpper(city[0]) + city.Substring(1));
            }
        }

        public string GetRoute()
        {
            string result = "";
            for (int i = 0; i < route.Count; i++)
            {
                result += route[i];
                if (i < route.Count - 1)
                    result += " -> ";
            }
            return result;
        }

        ///t07
        public override string ToString()
        {
            return ("Traveler: " + GetName() + " | Location: " + GetLocation() + " | Route: " + GetRoute());
        }

        ///t08
        public void ClearRoute()
        {
            route.Clear();
        }

        ///t09
        public int GetStopCount()
        {
            return route.Count;
        }

        ///t10
        public bool HasCity(string city)
        {
            city = char.ToUpper(city[0]) + city.Substring(1);

            return route.Contains(city);
        }

        ///t11
        public void SortRoute()
        {
            route.Sort();
        }

        ///t12
        public bool RemoveCity(string city)
        {
            city = char.ToUpper(city[0]) + city.Substring(1);
            return route.Remove(city);
        }

        ///t13
        public string GetNextStop()
        {
            if (route.Count == 0)
            {
                return null!;
            }
            else
            {
                return route[0];
            }
        }

        ///t14
        public string this[int index]
        {
            get => route[index];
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

        ///t16
        public object Clone()
        {
            var clone = (Traveler)this.MemberwiseClone(); //копіюємо поверхово
            clone.route = new List<string>(route); //копіюємо deep
            return clone;
        }


        //t00 route engine
        public virtual string GetTravelSummary()
        {
            return ("Traveler: " + GetName() + " | Location: " + GetLocation() + " | Route: " + GetRoute());
        }

        //t04 route engine
        public void SaveToFile(string filePath)
        {
            string fileName = filePath;

            var options = new JsonSerializerOptions { WriteIndented = true };

            string jsonString = JsonSerializer.Serialize(this, options);

            File.WriteAllText(fileName, jsonString);
        }

        public static Traveler LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException();
            }
            else
            {
                try
                {
                    string fileName = filePath;
                    string jsonString = File.ReadAllText(fileName);
                    Traveler test = JsonSerializer.Deserialize<Traveler>(jsonString);

                    return test;
                }
                catch (JsonException)
                {
                    throw new FileLoadException("Invalid travel data");
                }
            }
        }


        public bool PlanRouteTo(string destination, CityGraph map)
        {
            if (!(GetLocation() is null))
            {
                List<string> shortestPath = map.FindShortestPath(GetLocation(), destination);
                if (shortestPath is null || shortestPath.Count == 0)
                {
                    return false;
                }
                else
                {
                    route = shortestPath;
                    return true;
                }
            }
            else
            {
                if (route.Count == 0 || route[0] is null)
                {
                    return false;
                }
                else
                {
                    List<string> shortestPath = map.FindShortestPath(route[0], destination);
                    if (shortestPath is null || shortestPath.Count == 0)
                    {
                        return false;
                    }
                    else
                    {
                        route = shortestPath;
                        return true;
                    }
                }
            }
        }
    }
}