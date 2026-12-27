namespace Task1_1
{
    class Program
    {
        static void Main(string[] args)
        {
            double a, b, c, x, y;
            Console.WriteLine("=== Вычисление функции y = (a*|x| + (4/3)*b) / (c*x^2 + sqrt(x^4 + 1)) ===");
            Console.WriteLine();
            Console.Write("Введите значение a: ");
            a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите значение b: ");
            b = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите значение c: ");
            c = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите значение x: ");
            x = Convert.ToDouble(Console.ReadLine());
            double numerator = a * Math.Abs(x) + (4.0 / 3.0) * b;
            double denominator = c * Math.Pow(x, 2) + Math.Sqrt(Math.Pow(x, 4) + 1);
            y = numerator / denominator;
            Console.WriteLine();
            Console.WriteLine("--- Результаты расчёта ---");
            Console.WriteLine($"Введённое значение x = {x}");
            Console.WriteLine($"Рассчитанное значение y = {y:F6}");
            Console.WriteLine($"Значение y (округлённо до 4 знаков) = {Math.Round(y, 4)}");
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для завершения...");
            Console.ReadKey();
        }
    }
}
