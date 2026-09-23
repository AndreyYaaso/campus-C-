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
                string[] distance = line.Split(',');
                string[] citytocity = distance[0].Split('-'); //города делим
                int converted_distance = int.Parse(distance[1]);

                //ну тут першє місто
                if (!test.adjacencyList.TryGetValue(citytocity[0], out List<TEdge> edgim))
                {
                    edgim = new List<TEdge>();
                    test.adjacencyList.Add(citytocity[0], edgim);
                }
                edgim.Add(new TEdge(citytocity[1], converted_distance));
                test.printList.Add(citytocity[0] + "-" + citytocity[1] + "," + converted_distance);

                //тут друге
                if (!test.adjacencyList.TryGetValue(citytocity[1], out List<TEdge> edgim2))
                {
                    edgim2 = new List<TEdge>();
                    test.adjacencyList.Add(citytocity[1], edgim2);
                }
                edgim2.Add(new TEdge(citytocity[0], converted_distance));
                test.printList.Add(citytocity[1] + "-" + citytocity[0] + "," + converted_distance);

            }
            return test;
        }

        public override string ToString()
        {
            string str = "";
            str += string.Join("\n", printList);

            return str;
        }

        public List<string> FindShortestPath(string from, string to)
        {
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
                    break;
                }
                visited[current] = true;

                ///
                if (cities.ContainsKey(current))
                {
                    foreach (var aItem in adjacencyList[current])
                    {
                        string aCit = aItem.City;
                        int aDist = aItem.Distance;

                        if (cities[current] + aDist < cities[aCit])
                        {
                            cities[aCit] = cities[current] + aDist;
                            previous[aCit] = current;
                        }
                    }
                }
            }

            string curr = to;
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
            for (int i = 0; i < path.Count; i++)
            {
                if (adjacencyList.TryGetValue(path[i], out List<TEdge> test))
                {

                    foreach (var element in test)
                    {
                        if (element.City == path[1])
                        {
                            total += element.Distance;
                        }
                        else
                        {
                            return 0;
                        }
                    }
                }
            }
            return total;
        }
    }
}