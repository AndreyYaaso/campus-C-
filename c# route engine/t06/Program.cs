namespace Travelling
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter filename: ");
                string? our_file = Console.ReadLine()!;
                Traveler traveler = Traveler.LoadFromFile(our_file);

                Console.WriteLine(traveler.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine("File doesn’t exist");
            }

        }
    }

}

