using System;

namespace project
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            double x, y, z;

            while (true) {
            Console.Write("Введіть х: ");
                if (double.TryParse(Console.ReadLine(), out x))
                        break;
                Console.WriteLine("Помилка - некоректно введене значення.");
          
            }


            while (true)
            {
                Console.Write("Введіть y: ");
                if (double.TryParse(Console.ReadLine(), out y))
                    break;
                Console.WriteLine("Помилка - некоректно введене значення.");

            }

            while (true)
            {
                Console.Write("Введіть z: ");
                if (double.TryParse(Console.ReadLine(), out z))
                    break;
                Console.WriteLine("Помилка - некоректно введене значення.");

            }

            double s = (2 * Math.Cos(Math.Pow(x, 2)) - 1 / Math.Sqrt(2) + Math.Pow(Math.E, 2)) / (2.0 / 3.0 + Math.Sin(Math.Pow(y, (2 - z))));
            s = Math.Round(s, 3);
            Console.WriteLine("Результат: s=" + s);

        }
    }
    
}