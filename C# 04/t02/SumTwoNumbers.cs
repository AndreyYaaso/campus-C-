namespace t02;

public class Program
{
    static void Main(string[] args)
    {
        string? first_num = Console.ReadLine()!;
        int a = int.Parse(first_num);

        string? second_num = Console.ReadLine()!;
        int b = int.Parse(second_num);

        Console.WriteLine(a+b);
    }
}