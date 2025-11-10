using System;
using System.Threading;

namespace Variant29_Threads
{
    internal class Program
    {
        static int[] numbers = new int[10]; // масив на 10 елементів
        static Random rand = new Random();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Title = "Варіант 29 — Потоки T0 та T1";

            // 1. Ініціалізація масиву випадковими числами від 0 до 50
            Console.WriteLine("Масив чисел:");
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = rand.Next(0, 51);
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine("\n");

            // 2. Створення потоків
            Thread t0 = new Thread(Task0); // потік T0 — більше 10
            Thread t1 = new Thread(Task1); // потік T1 — парні числа

            // 3. Запуск потоків
            t0.Start();
            t1.Start();

            // 4. Очікування завершення обох потоків
            t0.Join();
            t1.Join();

            Console.WriteLine("\nОбробку масиву завершено!");
            Console.ReadKey();
        }

        // Потік T0 — рахує кількість чисел більших за 10
        static void Task0()
        {
            int count = 0;
            foreach (int n in numbers)
                if (n > 10) count++;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[T0] Кількість чисел > 10: {count}");
            Console.ResetColor();
        }

        // Потік T1 — рахує кількість парних чисел
        static void Task1()
        {
            int count = 0;
            foreach (int n in numbers)
                if (n % 2 == 0) count++;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[T1] Кількість парних чисел: {count}");
            Console.ResetColor();
        }
    }
}