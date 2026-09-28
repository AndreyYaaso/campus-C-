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
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException();
            }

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

        public override string ToString()
        {
            string str = "";
            str += string.Join("\n", printList);

            return str;
        }
    }

}