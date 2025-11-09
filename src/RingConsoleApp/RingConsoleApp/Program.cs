using System;
using RingLibrary;

namespace RingConsoleApp
{
    class Program
    {
        static void Main()
        {
            // Створюємо не-generic кільце
            Ring ring = new Ring();

            // Додавання елементів через оператор <<
            ring << "A";
            ring << "B";
            ring << "C";

            Console.WriteLine("Початкове кільце:");
            Console.WriteLine(ring);

            // Переміщення вперед
            ++ring;
            Console.WriteLine("\nПісля ++:");
            Console.WriteLine(ring.Read());

            // Переміщення назад
            --ring;
            Console.WriteLine("\nПісля --:");
            Console.WriteLine(ring.Read());

            // Видалення елемента
            object removed = ring >> 0; // >> повертає видалений об’єкт
            Console.WriteLine($"\nВидалено: {removed}");
            Console.WriteLine($"Після видалення одного елемента, кількість: {ring.Count}");

            // Неявне приведення до int
            int size = ring;
            Console.WriteLine($"\nНеявне приведення до int: {size}");
        }
    }
}
