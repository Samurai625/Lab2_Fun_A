using System;

class Program
{
    static void Main()
    {
        // Точність
        double eps = 0.001;

        // Початкове наближення
        double x1 = 0, x2 = 0, x3 = 0;
        double x1_new, x2_new, x3_new;

        int iteration = 0;

        Console.WriteLine("Метод простої ітерації (Варіант 10):");
        Console.WriteLine("Система:");
        Console.WriteLine("-1.5*x1 + x2 - 0.25*x3 = -4");
        Console.WriteLine("-x1 + 2.5*x2 + 0.25*x3 = 1");
        Console.WriteLine("0.5*x1 + 3.5*x2 + 6*x3 = 9");
        Console.WriteLine();

        Console.WriteLine("Ітерації:");

        while (true)
        {
            iteration++;

            // Ітераційні формули
            x1_new = 8.0 / 3.0 + (2.0 / 3.0) * x2 - (1.0 / 6.0) * x3;
            x2_new = (2.0 / 5.0) * x1 + (2.0 / 5.0) - (1.0 / 10.0) * x3;
            x3_new = 1.5 - (1.0 / 12.0) * x1 - (7.0 / 12.0) * x2;

            Console.WriteLine($"k={iteration}: x1={x1_new:F4}, x2={x2_new:F4}, x3={x3_new:F4}");

            // Перевірка точності
            if (Math.Abs(x1_new - x1) < eps &&
                Math.Abs(x2_new - x2) < eps &&
                Math.Abs(x3_new - x3) < eps)
            {
                break;
            }

            // Оновлення значень
            x1 = x1_new;
            x2 = x2_new;
            x3 = x3_new;
        }

        Console.WriteLine("\nРозв'язок із точністю eps = " + eps);
        Console.WriteLine($"x1 = {x1_new:F4}, x2 = {x2_new:F4}, x3 = {x3_new:F4}");
    }
}
