using System;

class Program
{
    static void Main()
    {
        double a = -Math.PI / 2;   // початок інтервалу
        double b = 3 * Math.PI / 2; // кінець інтервалу
        double dx = Math.PI / 3;   // крок

        Console.WriteLine("Таблиця значень функцiї y = cos^2(x) + 3sin(x)");
        Console.WriteLine("Використання циклу while:");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("   x\t\t|\ty");
        Console.WriteLine("---------------------------------");

        // цикл while
        double x = a;
        while (x <= b + 1e-10) // невелика похибка, щоб включити b
        {
            double y = Math.Cos(x) * Math.Cos(x) + 3 * Math.Sin(x);
            Console.WriteLine($"{x,10:F4}\t|\t{y,10:F4}");
            x += dx;
        }

        Console.WriteLine("\nВикористання циклу do...while:");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("   x\t\t|\ty");
        Console.WriteLine("---------------------------------");

        // цикл do..while
        x = a;
        do
        {
            double y = Math.Cos(x) * Math.Cos(x) + 3 * Math.Sin(x);
            Console.WriteLine($"{x,10:F4}\t|\t{y,10:F4}");
            x += dx;
        } while (x <= b + 1e-10);

        Console.ReadKey();
    }
}
