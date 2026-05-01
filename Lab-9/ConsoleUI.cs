using System;
using System.Collections.Generic;
using Lab09.Models;
using Lab09.Strategies;

namespace Lab09.UI
{
    // Форматування консольного виводу
    public static class ConsoleUI
    {
        public static void PrintHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            string line = new string('═', title.Length + 4);
            Console.WriteLine($"╔{line}╗");
            Console.WriteLine($"║  {title}  ║");
            Console.WriteLine($"╚{line}╝");
            Console.ResetColor();
        }

        public static void PrintSubHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"\n--- {title} ---");
            Console.ResetColor();
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[OK] {message}");
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ПОМИЛКА] {message}");
            Console.ResetColor();
        }

        public static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[i] {message}");
            Console.ResetColor();
        }

        public static void PrintMenuItem(string number, string text)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"  [{number}] ");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static string Prompt(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"> {prompt}: ");
            Console.ResetColor();
            return Console.ReadLine();
        }

        public static void WaitForKey()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Натисніть будь-яку клавішу для продовження...");
            Console.ResetColor();
            Console.ReadKey(true);
        }

        public static void PrintStudentsTable(List<Student> students, IGradeEvaluationStrategy strategy)
        {
            if (students == null || students.Count == 0)
            {
                PrintInfo("Список студентів порожній");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("+----------+--------------------+----------------------+--------+--------+--------+----------------+");
            Console.WriteLine("| ID       | Ім'я               | Тип                  | Курс   | Оцінок | Серед. | Рейтинг        |");
            Console.WriteLine("+----------+--------------------+----------------------+--------+--------+--------+----------------+");
            Console.ResetColor();

            foreach (var s in students)
            {
                decimal avg = s.CalculateAverageGrade();
                string rating = strategy.EvaluatePerformance(avg);
                string fullName = $"{s.Name} {s.Surname}";

                Console.WriteLine($"| {Pad(s.Id, 8)} | " +
                                  $"{Pad(fullName, 18)} | " +
                                  $"{Pad(s.GetStudentType(), 20)} | " +
                                  $"{Pad(s.Course.ToString(), 6)} | " +
                                  $"{Pad(s.Grades.Count.ToString(), 6)} | " +
                                  $"{Pad(avg.ToString("F2"), 6)} | " +
                                  $"{Pad(rating, 14)} |");
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("+----------+--------------------+----------------------+--------+--------+--------+----------------+");
            Console.ResetColor();

            Console.WriteLine($"\nВсього студентів: {students.Count}");
            Console.WriteLine($"Поточна система оцінювання: {strategy.Name}");
        }

        public static void PrintStudentDetails(Student student, IGradeEvaluationStrategy strategy)
        {
            if (student == null) return;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n┌─ Студент #{student.Id} ──────────────");
            Console.ResetColor();

            Console.WriteLine($"│ ПІБ:           {student.Name} {student.Surname}");
            Console.WriteLine($"│ Тип:           {student.GetStudentType()}");
            Console.WriteLine($"│ Курс:          {student.Course}");

            if (student.Grades.Count > 0)
                Console.WriteLine($"│ Оцінки:        {string.Join(", ", student.Grades)}");
            else
                Console.WriteLine($"│ Оцінки:        (немає)");

            decimal avg = student.CalculateAverageGrade();
            Console.WriteLine($"│ Середній бал:  {avg:F2}");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"│ Рейтинг:       {strategy.EvaluatePerformance(avg)} ({strategy.Name})");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"└──────────────────────────────────");
            Console.ResetColor();
        }

        private static string Pad(string s, int width)
        {
            s ??= "";
            if (s.Length >= width) return s.Substring(0, width);
            return s + new string(' ', width - s.Length);
        }
    }
}
