namespace Task2_2
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите вещественное число x: ");
            string input = Console.ReadLine();

            double x;
            if (!double.TryParse(input, out x))
            {
                Console.WriteLine("Ошибка: введено не число. Программа завершена.");
                return;
            }
            double y;
            if (x < -5)
            {
                y = x + 5;
            }
            else if (x <= 5)
            {
                y = x * x;
            }
            else
            {
                y = 10;
            }
            Console.WriteLine($"При x = {x} получаем y = {y}");
        }
    }
}