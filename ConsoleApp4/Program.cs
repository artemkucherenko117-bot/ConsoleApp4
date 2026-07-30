using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть x: ");
        int x = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введіть y: ");
        int y = Convert.ToInt32(Console.ReadLine());

        double result = (double)(x + y) / 2;

        Console.WriteLine($"Результат = {result}");
    }
}