using System;
using System.Collections.Generic;

namespace SynergyPractice
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Защита от служебных аргументов среды тестирования (например, "--parentprocessid"),
            // которые Visual Studio может передавать при запуске тестов.
            if (args.Length > 0 && args[0].StartsWith("--"))
                args = Array.Empty<string>();

            // Создаём список работников
            List<Worker> workers = new List<Worker>();

            // Запрашиваем количество работников
            Console.Write("Введите количество работников: ");
            if (!int.TryParse(Console.ReadLine(), out int count))
            {
                // Если ввод некорректный — выводим сообщение и ставим 0
                Console.WriteLine("Ошибка ввода! Количество работников = 0");
                count = 0;
            }

            // Ввод данных о каждом работнике
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nРаботник №{i + 1}");

                // Фамилия и инициалы
                Console.Write("Фамилия и инициалы: ");
                string? name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name)) name = "Неизвестный";

                // Должность
                Console.Write("Должность: ");
                string? position = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(position)) position = "Не указано";

                // Зарплата
                Console.Write("Зарплата: ");
                if (!double.TryParse(Console.ReadLine(), out double salary))
                {
                    Console.WriteLine("Ошибка ввода! Зарплата = 0");
                    salary = 0;
                }

                // Год поступления на работу
                Console.Write("Год поступления на работу: ");
                if (!int.TryParse(Console.ReadLine(), out int year))
                {
                    Console.WriteLine("Ошибка ввода! Год = текущий");
                    year = DateTime.Now.Year;
                }

                // Добавляем работника в список
                workers.Add(new Worker(name, position, salary, year));
            }

            // Запрашиваем минимальный стаж
            Console.Write("\nВведите минимальный стаж (в годах): ");
            if (!int.TryParse(Console.ReadLine(), out int requiredExperience))
            {
                Console.WriteLine("Ошибка ввода! Стаж = 0");
                requiredExperience = 0;
            }

            bool found = false;

            Console.WriteLine("\nРаботники со стажем выше указанного:");

            // Проверяем каждого работника на соответствие стажу
            foreach (var worker in workers)
            {
                if (worker.GetExperience() > requiredExperience)
                {
                    Console.WriteLine(worker.GetFullName());
                    found = true;
                }
            }

            // Если ни один работник не подошёл
            if (!found)
            {
                Console.WriteLine("Нет работников с таким стажем.");
            }
        }
    }
}
