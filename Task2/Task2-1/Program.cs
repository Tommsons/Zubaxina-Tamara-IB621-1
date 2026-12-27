namespace Task2_1
{
    public enum OperationType
    {
        Arithmetic = 1,
        Division = 2
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Калькулятор ===");
            Console.WriteLine("1 - Сумма, разность, произведение, частное");
            Console.WriteLine("2 - Остаток и целая часть от деления");
            Console.Write("Выберите режим (1 или 2): ");

            OperationType operation = ReadOperation();

            double a = ReadNumber("Введите первое число: ");
            double b = ReadNumber("Введите второе число: ");

            switch (operation)
            {
                case OperationType.Arithmetic:
                    PerformArithmetic(a, b);
                    break;
                case OperationType.Division:
                    PerformDivision(a, b);
                    break;
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        static OperationType ReadOperation()
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out int choice) &&
                    (choice == 1 || choice == 2))
                {
                    return (OperationType)choice;
                }
                Console.Write("Ошибка! Введите 1 или 2: ");
            }
        }
        static double ReadNumber(string prompt)
        {
            double value;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out value))
                    return value;
                Console.WriteLine("Ошибка! Введите корректное число.");
            }
        }
        static void PerformArithmetic(double a, double b)
        {
            Console.WriteLine($"Сумма: {a + b}");
            Console.WriteLine($"Разность: {a - b}");
            Console.WriteLine($"Произведение: {a * b}");

            if (b != 0)
                Console.WriteLine($"Частное: {a / b}");
            else
                Console.WriteLine("Частное: деление на ноль невозможно");
        }
        static void PerformDivision(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Ошибка: деление на ноль невозможно.");
                return;
            }
            Console.WriteLine($"Остаток от деления: {a % b}");
            Console.WriteLine($"Целая часть от деления: {Math.Truncate(a / b)}");
        }
    }
}
