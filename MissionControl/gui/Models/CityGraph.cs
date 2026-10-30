using System.Collections.Generic;
using System;
using System.IO;
using System.Xml.Schema;


namespace Travelling
{
    public class TEdge
    {
        private string city;
        private int distance;
        public TEdge(string city, int distance)
        {
            this.city = city;
            this.distance = distance;
        }
        public string City
        {
            get
            {
                return city;
            }
        }
        public int Distance
        {
            get
            {
                return distance;
            }
        }
    }

    public class CityGraph
    {
        private Dictionary<string, List<TEdge>> adjacencyList;
        private List<string> printList = new List<string>();

        public CityGraph()
        {
            adjacencyList = new Dictionary<string, List<TEdge>>();
        }

        public static CityGraph LoadFromFile(string filePath)
        {
            CityGraph test = new CityGraph();
            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                if (String.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] distance = line.Split(',');
                string[] citytocity = distance[0].Split('-'); //города делим
                int converted_distance = int.Parse(distance[1]);

                //ну тут першє місто
                if (!test.adjacencyList.TryGetValue(citytocity[0].Trim(), out List<TEdge> edgim))
                {
                    edgim = new List<TEdge>();
                    test.adjacencyList.Add(citytocity[0].Trim(), edgim);
                }
                edgim.Add(new TEdge(citytocity[1].Trim(), converted_distance));
                test.printList.Add(citytocity[0].Trim() + "-" + citytocity[1].Trim() + "," + converted_distance);

                //тут друге
                if (!test.adjacencyList.TryGetValue(citytocity[1].Trim(), out List<TEdge> edgim2))
                {
                    edgim2 = new List<TEdge>();
                    test.adjacencyList.Add(citytocity[1].Trim(), edgim2);
                }
                edgim2.Add(new TEdge(citytocity[0].Trim(), converted_distance));
                test.printList.Add(citytocity[1].Trim() + "-" + citytocity[0].Trim() + "," + converted_distance);

            }
            return test;
        }


        //оказалось все работает
        public bool addelement(string first_city, string second_city, int distance)
        {
            first_city = char.ToUpper(first_city[0]) + first_city.Substring(1);
            second_city = char.ToUpper(second_city[0]) + second_city.Substring(1);

            if (adjacencyList.ContainsKey(first_city))
            {
                if (adjacencyList.TryGetValue(first_city.Trim(), out List<TEdge> edgim_kill))
                {
                    foreach (var test in edgim_kill)
                    {
                        if (test.City == second_city)
                        {
                            return false;
                        }
                    }
                }
            }
            if (adjacencyList.ContainsKey(second_city))
            {
                if (adjacencyList.TryGetValue(second_city.Trim(), out List<TEdge> edgim_kill))
                {

                    foreach (var test in edgim_kill)
                    {
                        if (test.City == first_city)
                        {
                            return false;
                        }
                    }
                }
            }
            if (!adjacencyList.TryGetValue(first_city.Trim(), out List<TEdge> edgim))
            {
                edgim = new List<TEdge>();
                adjacencyList.Add(first_city.Trim(), edgim);
            }
            edgim.Add(new TEdge(second_city.Trim(), distance));
            printList.Add(first_city.Trim() + "-" + second_city.Trim() + "," + distance);

            //тут друге
            if (!adjacencyList.TryGetValue(second_city.Trim(), out List<TEdge> edgim2))
            {
                edgim2 = new List<TEdge>();
                adjacencyList.Add(second_city.Trim(), edgim2);
            }
            edgim2.Add(new TEdge(first_city.Trim(), distance));
            printList.Add(second_city.Trim() + "-" + first_city.Trim() + "," + distance);
            return true;
        }


        //тоже надо фиксить
        public bool removeelement(string first_city, string second_city)
        {

            first_city = char.ToUpper(first_city[0]) + first_city.Substring(1);
            second_city = char.ToUpper(second_city[0]) + second_city.Substring(1);
            int counterofbool = 0;


            if (adjacencyList.ContainsKey(first_city))
            {
                TEdge removetest = null;
                if (adjacencyList.TryGetValue(first_city.Trim(), out List<TEdge> edgim_kill))
                {

                    foreach (var test in edgim_kill)
                    {
                        if (test.City == second_city)
                        {
                            removetest = test;
                            printList.Remove(second_city + "-" + first_city + "," + test.Distance);
                            printList.Remove(first_city + "-" + second_city + "," + test.Distance);
                            break;
                        }

                    }

                    if (edgim_kill.Remove(removetest))
                    {
                        counterofbool = counterofbool + 1;
                    }

                }
            }

            // разделить для удобства
            if (adjacencyList.ContainsKey(second_city))
            {
                TEdge removetest = null;
                if (adjacencyList.TryGetValue(second_city.Trim(), out List<TEdge> edgim_kill))
                {

                    foreach (var test in edgim_kill)
                    {
                        if (test.City == first_city)
                        {
                            removetest = test;
                            printList.Remove(first_city + "-" + second_city + "," + test.Distance);
                            printList.Remove(second_city + "-" + first_city + "," + test.Distance);
                            break;
                        }

                    }
                    if (edgim_kill.Remove(removetest))
                    {
                        counterofbool = counterofbool + 1;
                    }

                }
            }
            if (counterofbool == 2)
            {
                return true;
            }
            else
            {
                return false;
            }
        }



        public override string ToString()
        {
            Console.WriteLine(adjacencyList.Count);

            string str = "";
            str += string.Join("\n", printList);

            return str;
        }



        public List<string> FindShortestPath(string from, string to)
        {
            from = from.Trim();
            from = from[0].ToString().ToUpper() + from.Substring(1);

            to = to[0].ToString().ToUpper() + to.Substring(1);
            to = to.Trim();

            if (!(adjacencyList.ContainsKey(from)) || !(adjacencyList.ContainsKey(to)))
            {
                return null!;
            }

            Dictionary<string, int> cities = new Dictionary<string, int>();
            Dictionary<string, bool> visited = new Dictionary<string, bool>();
            Dictionary<string, string> previous = new Dictionary<string, string>();
            List<string> whole_path = new List<string>();

            foreach (var city in adjacencyList.Keys)
            {
                cities[city] = int.MaxValue;
            }
            foreach (var city in adjacencyList.Keys)
            {
                visited[city] = false;
            }

            cities[from] = 0;
            ///
            for (int i = 0; i < cities.Values.Count; i++)
            {
                int min_dist = int.MaxValue;
                string current = null;
                foreach (var (city, distance) in cities)
                {
                    if (visited[city] == false && distance < min_dist)
                    {
                        min_dist = distance;
                        current = city;
                    }
                }
                if (current == null)
                {
                    break; //фиксануть 
                }
                visited[current] = true;

                ///
                if (cities.ContainsKey(current))
                {
                    foreach (var aItem in adjacencyList[current])
                    {
                        string aCit = aItem.City;
                        int aDist = aItem.Distance;

                        if (cities[current] >= int.MaxValue)
                        {
                            continue;
                        }
                        if (cities[current] + aDist < cities[aCit])
                        {
                            cities[aCit] = cities[current] + aDist;
                            previous[aCit] = current; //записуємо щоб потів шлях восстановити
                        }
                    }
                }
            }

            string curr = to;
            if (cities[to] == int.MaxValue)
            {
                return null!;
            }
            while (curr != from)
            {
                whole_path.Add(curr);
                curr = previous[curr];
            }
            whole_path.Add(from);
            whole_path.Reverse();


            return whole_path;
        }

        public int GetPathDistance(List<string> path)
        {

            int total = 0;
            for (int i = 0; i < path.Count - 1; i++)
            {
                if (adjacencyList.TryGetValue(path[i], out List<TEdge> test))
                {

                    foreach (var element in test)
                    {
                        if (element.City == path[i + 1])
                        {
                            total += element.Distance;
                        }
                    }
                }
            }
            return total;
        }

        public bool iscontainscity(string city)
        {
            city = city[0].ToString().ToUpper() + city.Substring(1);
            city = city.Trim();

            if (adjacencyList.ContainsKey(city))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}