using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab09.Models
{
    // Абстрактний клас студента
    public abstract class Student
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Course { get; set; }
        public List<int> Grades { get; set; }

        protected Student()
        {
            Id = Guid.NewGuid().ToString().Substring(0, 8);
            Grades = new List<int>();
        }

        public abstract string GetStudentType();

        public abstract decimal CalculateAverageGrade();
    }

    public class BachelorStudent : Student
    {
        public override string GetStudentType() => "Бакалавр";

        public override decimal CalculateAverageGrade()
        {
            return Grades.Any() ? (decimal)Grades.Average() : 0;
        }
    }

    public class MasterStudent : Student
    {
        public override string GetStudentType() => "Магістр";

        public override decimal CalculateAverageGrade()
        {
            return Grades.Any() ? (decimal)Grades.Average() : 0;
        }
    }

    public class PhDStudent : Student
    {
        private const decimal DIFFICULTY_BONUS = 1.1m;

        public override string GetStudentType() => "Аспірант (PhD)";

        public override decimal CalculateAverageGrade()
        {
            if (!Grades.Any()) return 0;
            // Обмежуємо 100 зверху
            decimal avg = (decimal)Grades.Average() * DIFFICULTY_BONUS;
            return Math.Min(avg, 100);
        }
    }

    public class ExchangeStudent : Student
    {
        public override string GetStudentType() => "Студент за обміном";

        public override decimal CalculateAverageGrade()
        {
            return Grades.Any() ? (decimal)Grades.Average() : 0;
        }
    }
}
