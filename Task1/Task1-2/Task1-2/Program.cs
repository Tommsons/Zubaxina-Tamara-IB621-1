namespace Task1_2

{
    static void Main(string[] args)
    {
        Console.Write("Введите объем информации в байтах (V): ");///фф
        double v = Convert.ToDouble(Console.ReadLine());
        double megabytes = v / (1024 * 1024);
        double gigabytes = v / (1024 * 1024 * 1024);
        Console.WriteLine();
        Console.WriteLine("Объем в мегабайтах: " + megabytes);
        Console.WriteLine("Объем в гигабайтах: " + gigabytes);
        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}

