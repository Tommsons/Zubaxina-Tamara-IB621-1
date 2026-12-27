namespace Task1_3
{
    class Program
    {
        static void Main(string[] args)
        {
            double R1, R2, R3, Rобщ;
            Console.WriteLine("Введите сопротивление R1 (Ом):");
            R1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите сопротивление R2 (Ом):");
            R2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите сопротивление R3 (Ом):");

            R3 = Convert.ToDouble(Console.ReadLine());
            Rобщ = R1 + R2 + R3;
            Console.WriteLine("Общее сопротивление соединения = " + Rобщ + " Ом");
            Console.ReadKey();
        }
    }
}
