using System;

namespace SynergyPractice
{
    // Класс Worker описывает работника
    public class Worker
    {
        // Поля класса
        private string fullName;   // ФИО
        private string position;   // должность
        private double salary;     // зарплата
        private int startYear;     // год начала работы

        // Конструктор по умолчанию
        public Worker()
        {
            fullName = "Не указано";
            position = "Не указано";
            salary = 0;
            startYear = DateTime.Now.Year;
        }

        // Конструктор с параметрами
        public Worker(string fullName, string position, double salary, int startYear)
        {
            this.fullName = fullName;
            this.position = position;
            this.salary = salary;
            this.startYear = startYear;
        }

        // Геттеры (методы для получения значений)
        public string GetFullName() => fullName;
        public string GetPosition() => position;
        public double GetSalary() => salary;
        public int GetExperience() => DateTime.Now.Year - startYear;

        // Сеттеры (методы для изменения значений)
        public void SetFullName(string name) => fullName = name;
        public void SetPosition(string pos) => position = pos;
        public void SetSalary(double sal) => salary = sal;
        public void SetStartYear(int year) => startYear = year;
    }
}
