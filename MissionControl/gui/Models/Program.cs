// namespace Travelling
// {

//     class Program
//     {
//         static void Main(string[] args)
//         {
//             Console.Write("Enter map filename: ");

//             string filename;

//             filename = Console.ReadLine();

//             //
//             Console.Write("Enter traveler name: ");

//             string name;

//             name = Console.ReadLine();

//             ///
//             Console.Write("Enter starting location: ");

//             string location;

//             location = Console.ReadLine();

//             ///
//             Console.Write("Enter destination: ");

//             string destination;

//             destination = Console.ReadLine();

//             //
//             CityGraph graph = CityGraph.LoadFromFile(filename);

//             Logger<string> logger = new Logger<string>();

//             Traveler traveler = new Traveler(name);
//             traveler.SetLocation(location);
//             if (traveler.PlanRouteTo(destination, graph) == false)
//             {
//                 Console.WriteLine("No route to find!");
//                 return;
//             }
//             else
//             {
//                 traveler.PlanRouteTo(destination, graph);
//                 Console.WriteLine(traveler);
//                 List<string> width_path = new List<string>(graph.FindShortestPath(location, destination));
//                 Console.WriteLine("Total distance: " + graph.GetPathDistance(width_path) + " km");
//                 logger.Add("Traveler " + traveler.GetName() + " planned route " + traveler.GetRoute());
//                 logger.Flush("log.txt");
//             }

//         }
//     }
// }