namespace Task1_2
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Введите объём информации в байтах (V): ");
            double V = Convert.ToDouble(Console.ReadLine());
            if (V < 0)
            {
                Console.WriteLine("Ошибка: объём информации не может быть отрицательным.");
                return;
            }
            const double KB = 1024.0;
            const double MB = 1024.0 * 1024.0;
            const double GB = 1024.0 * 1024.0 * 1024.0;
            double megabytes = V / MB;
            double gigabytes = V / GB;
            Console.WriteLine();
            Console.WriteLine($"Объём: {V} байт");
            Console.WriteLine($"В мегабайтах: {megabytes:F6} Мбайт");
            Console.WriteLine($"В гигабайтах: {gigabytes:F6} Гбайт");
        }
    }
}


