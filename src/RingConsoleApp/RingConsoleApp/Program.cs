using System;
using RingLibrary;

namespace RingConsoleApp
{
    class Program
    {
        static void Main()
        {
            Ring ring = new Ring();

            ring << "A";
            ring << "B";
            ring << "C";

            Console.WriteLine("🔵 Початкове кільце:");
            Console.WriteLine(ring);

            Console.WriteLine($"\nПоточний елемент: {ring.Current}");
            Console.WriteLine($"Перший: {ring.First}");
            Console.WriteLine($"Останній: {ring.Last}");
            Console.WriteLine($"Кількість: {ring.Count}");
            Console.WriteLine($"Порожнє? {ring.IsEmpty}");

            ++ring;
            Console.WriteLine($"\nПісля ++: {ring.Read()}");

            --ring;
            Console.WriteLine($"Після --: {ring.Read()}");

            object item0 = ring >> 0;
            Console.WriteLine($"\nЕлемент за індексом 0: {item0}");

            ring.Remove("B");
            Console.WriteLine("\nПісля видалення 'B':");
            Console.WriteLine(ring);
            Console.WriteLine($"Кількість: {ring.Count}");

            ring.Clear();
            Console.WriteLine("\nПісля очищення:");
            Console.WriteLine(ring);
            Console.WriteLine($"Порожнє? {ring.IsEmpty}");
        }
    }
}
