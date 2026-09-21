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

            //тут друге
            if (!test.adjacencyList.TryGetValue(citytocity[1], out List<TEdge> edgim2))
            {
                edgim2 = new List<TEdge>();
                test.adjacencyList.Add(citytocity[1], edgim2);
            }
            edgim2.Add(new TEdge(citytocity[0], converted_distance));
        }
        return test;
    }

    public override string ToString()
    {
        string str = "";


        foreach (var (key, val) in adjacencyList)  // раскладываем объект на свойства
        {

            foreach (var test in val)
            {
                Console.WriteLine($"{key}-{test.City},{test.Distance}");

            }
        }
        return str;
    }
    static void Main()
    {
        CityGraph graph = CityGraph.LoadFromFile("map.txt");
        Console.WriteLine(graph);
    }
}
