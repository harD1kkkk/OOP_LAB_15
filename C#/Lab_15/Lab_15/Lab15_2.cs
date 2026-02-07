using System;

public class Lab15_2
{
    public static void Run()
    {
        Console.Write("Enter N: ");
        int N = int.Parse(Console.ReadLine());

        Console.Write("Enter k: ");
        int k = int.Parse(Console.ReadLine());

        double s1 = SumWhile(N, k);
        double s2 = SumDoWhile(N, k);
        double s3 = SumForInc(N, k);
        double s4 = SumForDec(N, k);

        Console.WriteLine($"while      = {s1}");
        Console.WriteLine($"do while   = {s2}");
        Console.WriteLine($"for i++    = {s3}");
        Console.WriteLine($"for i--    = {s4}");
    }

    static double SumWhile(int N, int k)
    {
        double sum = 0;
        int i = k;
        while (i <= N)
        {
            sum += (double)(i * i) / (k * k + N * N);
            i++;
        }
        return sum;
    }

    static double SumDoWhile(int N, int k)
    {
        double sum = 0;
        int i = k;
        do
        {
            sum += (double)(i * i) / (k * k + N * N);
            i++;
        } while (i <= N);
        return sum;
    }

    static double SumForInc(int N, int k)
    {
        double sum = 0;
        for (int i = k; i <= N; i++)
            sum += (double)(i * i) / (k * k + N * N);
        return sum;
    }

    static double SumForDec(int N, int k)
    {
        double sum = 0;
        for (int i = N; i >= k; i--)
            sum += (double)(i * i) / (k * k + N * N);
        return sum;
    }
}
