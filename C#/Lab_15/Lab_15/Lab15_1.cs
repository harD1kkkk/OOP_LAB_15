using System;

public class Lab15_1
{
    public static void Run()
    {
        Console.Write("Enter x: ");
        double x = double.Parse(Console.ReadLine());

        double yFull = CalculateFull(x);
        double yShort = CalculateShort(x);

        Console.WriteLine($"y (full if/else)  = {yFull}");
        Console.WriteLine($"y (ternary)      = {yShort}");
    }

    static double CalculateFull(double x)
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

    static double CalculateShort(double x)
    {
        double f =
            x <= 0
            ? Math.Log(Math.Abs(Math.Sin(x))) + Math.Pow(x, 7)
            : x <= 3
                ? 1 / Math.Tan(Math.Abs(x + 1) / 2)
                : 3 * x - Math.Pow(x, 5);

        return 1 + 9 * x + f;
    }
}
