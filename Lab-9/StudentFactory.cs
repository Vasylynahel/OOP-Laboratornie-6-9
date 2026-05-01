using System;
using Lab09.Models;

namespace Lab09.Factory
{
    // Фабрика студентів (Factory Method)
    public class StudentFactory
    {
        public enum StudentType
        {
            Bachelor,
            Master,
            PhD,
            Exchange
        }

        public Student CreateStudent(StudentType type)
        {
            switch (type)
            {
                case StudentType.Bachelor:
                    return new BachelorStudent();
                case StudentType.Master:
                    return new MasterStudent();
                case StudentType.PhD:
                    return new PhDStudent();
                case StudentType.Exchange:
                    return new ExchangeStudent();
                default:
                    throw new ArgumentException($"Невідомий тип студента: {type}");
            }
        }

        public static string GetTypeDisplayName(StudentType type)
        {
            switch (type)
            {
                case StudentType.Bachelor: return "Бакалавр";
                case StudentType.Master: return "Магістр";
                case StudentType.PhD: return "Аспірант (PhD) - бонус 10% до середнього";
                case StudentType.Exchange: return "Студент за обміном";
                default: return type.ToString();
            }
        }
    }
}
