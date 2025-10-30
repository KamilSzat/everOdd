using System;

public class Program
{
    public static void ShowNumbers(int limit)
    {
        for (int i = 0; i <= limit; i++)
        {
            Console.WriteLine($"{i} {(i % 2 == 0 ? "EVEN" : "ODD")}");
        }
    }

    public static void Main(string[] args)
    {
        ShowNumbers(0);
    }
}