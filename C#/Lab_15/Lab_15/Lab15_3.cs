using System;

public class Lab15_3
{
    public static void Run()
    {
        Console.Write("Enter X_start: ");
        double xStart = double.Parse(Console.ReadLine());

        Console.Write("Enter X_end: ");
        double xEnd = double.Parse(Console.ReadLine());

        Console.Write("Enter dX: ");
        double dx = double.Parse(Console.ReadLine());

        Console.WriteLine("\n  x\t\t y");
        Console.WriteLine("---------------------------");

        for (double x = xStart; x <= xEnd; x += dx)
        {
            double y;
            if (x == 0)
            {
                Console.WriteLine($"{x:F4}\t undefined");
            }
            else
            {
                y = Calculate(x);
                Console.WriteLine($"{x:F4}\t {y:F6}");
            }
        }
    }

    static double Calculate(double x)
    {
        double f;

        if (x <= 0)
            f = Math.Log(Math.Abs(Math.Sin(x))) + Math.Pow(x, 7);
        else if (x <= 3)
            f = 1 / Math.Tan(Math.Abs(x + 1) / 2);
        else
            f = 3 * x - Math.Pow(x, 5);

        return 1 + 9 * x + f;
    }
}
