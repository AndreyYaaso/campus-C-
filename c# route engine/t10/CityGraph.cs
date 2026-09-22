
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

    List<string> FindShortestPath(string from, string to)
    {
        int vertices = adjacencyList.Count();
        int[] total_distance = new int[vertices];
        bool[] passed = new bool[vertices]; //для д-ікстри треба позначати що пройшли


        for (int i = 0; i < vertices; i++)
        {
            total_distance[i] = int.MaxValue;
            passed[i] = false;
        }

        total_distance[adjacencyList.Keys.ToList().IndexOf(from)] = 0; //робимо місту дістанцію 0


        string[] previous = new int[vertices];
        // for (int i = 0; i < vertices; i++)
        // {
        //     previous[i] = -1;
        // }


        for (int count = 0; count < vertices - 1; count++)
        {

            int min = int.MaxValue;
            int minindx = -1;
            for (int i = 0; i < vertices; i++)
            {
                if (passed[i] == false && total_distance[i] < min)
                {
                    min = total_distance[i];
                    minindx = i;
                }
            }

            passed[minindx] = true;
            string passed_city = adjacencyList.Keys.ElementAt(minindx);

            foreach (var another in adjacencyList[passed_city])
            {
                Console.WriteLine(another);
                previous.add(another);
            }

            return previous;

        }
    }

    static void Main()
    {
        CityGraph graph = CityGraph.LoadFromFile("map.txt");
        Console.WriteLine(graph);
    }
}