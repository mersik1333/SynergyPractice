using NUnit.Framework;
using SynergyPractice; // подключаем основной проект
using System;
using System.IO;

namespace WorkerTests
{
    [TestFixture] // атрибут NUnit, обозначает класс с тестами
    public class ProgramTests
    {
        [Test] // тест №1: нет работников
        public void Program_ShouldHandleNoWorkers()
        {
            // имитируем ввод: 0 работников, стаж 5 лет
            string input = "0\n5\n";
            using var reader = new StringReader(input);
            Console.SetIn(reader);

            // перенаправляем вывод в строку
            using var writer = new StringWriter();
            Console.SetOut(writer);

            // запускаем основную программу
            SynergyPractice.Program.Main(Array.Empty<string>());

            // проверяем результат
            string output = writer.ToString();
            Assert.That(output, Does.Contain("Нет работников с таким стажем."));
        }

        [Test] // тест №2: один работник со стажем
        public void Program_ShouldFindWorkerWithExperience()
        {
            // вводим данные работника
            string input = "1\nИванов И.И.\nПреподаватель\n50000\n2010\n5\n";
            using var reader = new StringReader(input);
            Console.SetIn(reader);

            using var writer = new StringWriter();
            Console.SetOut(writer);

            SynergyPractice.Program.Main(Array.Empty<string>());

            string output = writer.ToString();
            Assert.That(output, Does.Contain("Иванов И.И."));
        }

        [Test] // тест №3: некорректный ввод количества работников
        public void Program_ShouldHandleInvalidInput()
        {
            string input = "abc\n0\n"; // вместо числа введено "abc"
            using var reader = new StringReader(input);
            Console.SetIn(reader);

            using var writer = new StringWriter();
            Console.SetOut(writer);

            SynergyPractice.Program.Main(Array.Empty<string>());

            string output = writer.ToString();
            Assert.That(output, Does.Contain("Ошибка ввода! Количество работников = 0"));
        }
    }
}
