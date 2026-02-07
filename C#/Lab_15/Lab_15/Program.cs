using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Choose task:");
        Console.WriteLine("1 - Lab15_1");
        Console.WriteLine("2 - Lab15_2");
        Console.WriteLine("3 - Lab15_3");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Lab15_1.Run();
                break;
            case 2:
                Lab15_2.Run();
                break;
            case 3:
                Lab15_3.Run();
                break;
            default:
                Console.WriteLine("Invalid choice");
                break;
        }
    }
}
