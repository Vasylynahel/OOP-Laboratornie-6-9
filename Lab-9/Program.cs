using System;
using System.Collections.Generic;
using Lab09.Commands;
using Lab09.Factory;
using Lab09.Iterators;
using Lab09.Models;
using Lab09.Observers;
using Lab09.Services;
using Lab09.Storage;
using Lab09.Strategies;
using Lab09.UI;

namespace Lab09
{
    class Program
    {
        private static StudentManager _studentManager;
        private static StudentFactory _studentFactory;
        private static StudentStatusNotifier _notifier;
        private static IGradeEvaluationStrategy _gradeStrategy;
        private static CommandHistory _commandHistory;
        private static InMemoryHistoryObserver _historyObserver;

        private const string StudentsFilePath = "students.json";
        private const string LogFilePath = "students.log";

        private static readonly List<IGradeEvaluationStrategy> AvailableStrategies =
            new List<IGradeEvaluationStrategy>
        {
            new TraditionalGradeStrategy(),
            new ECTSGradeStrategy(),
            new ExtendedFivePointStrategy(),
            new PassFailStrategy()
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            try
            {
                InitializeSystem();
                RunMainLoop();
            }
            catch (Exception ex)
            {
                ConsoleUI.PrintError($"Критична помилка: {ex.Message}");
                Console.ReadKey();
            }
        }

        private static void InitializeSystem()
        {
            IStudentStorage storage = new JsonStudentStorage(StudentsFilePath);
            _studentManager = new StudentManager(storage);
            _studentFactory = new StudentFactory();
            _commandHistory = new CommandHistory();

            _notifier = new StudentStatusNotifier();
            _notifier.AddObserver(new ConsoleNotificationObserver());
            _notifier.AddObserver(new FileLogObserver(LogFilePath));
            _historyObserver = new InMemoryHistoryObserver();
            _notifier.AddObserver(_historyObserver);

            _gradeStrategy = AvailableStrategies[0];

            int count = _studentManager.GetAllStudents().Count;
            if (count > 0)
                ConsoleUI.PrintInfo($"Завантажено {count} студент(а/ів) з файлу");
        }

        private static void RunMainLoop()
        {
            bool continueRunning = true;
            while (continueRunning)
            {
                ShowMenu();
                var choice = Console.ReadLine();

                Console.WriteLine();
                switch (choice)
                {
                    case "1": CreateStudent(); break;
                    case "2": AddGradeToStudent(); break;
                    case "3": ShowStudentList(); break;
                    case "4": ShowStudentDetails(); break;
                    case "5": ShowTotalAverageGrade(); break;
                    case "6": ChangeGradeEvaluationStrategy(); break;
                    case "7": ChangeStudentCourse(); break;
                    case "8": UndoLastCommand(); break;
                    case "9": ShowNotificationHistory(); break;
                    case "10": FilterStudents(); break;
                    case "11": RemoveStudent(); break;
                    case "0": continueRunning = false; break;
                    default:
                        ConsoleUI.PrintError("Невірний вибір. Спробуйте ще раз.");
                        break;
                }

                if (continueRunning)
                {
                    ConsoleUI.WaitForKey();
                    Console.Clear();
                }
            }

            ConsoleUI.PrintInfo("До побачення!");
        }

        private static void ShowMenu()
        {
            ConsoleUI.PrintHeader("Система обліку студентів");
            Console.WriteLine();
            ConsoleUI.PrintMenuItem("1", "Створити нового студента");
            ConsoleUI.PrintMenuItem("2", "Додати оцінку студенту");
            ConsoleUI.PrintMenuItem("3", "Показати список студентів");
            ConsoleUI.PrintMenuItem("4", "Деталі студента");
            ConsoleUI.PrintMenuItem("5", "Середній бал по групі");
            ConsoleUI.PrintMenuItem("6", "Змінити систему оцінювання");
            ConsoleUI.PrintMenuItem("7", "Змінити курс студента");
            ConsoleUI.PrintMenuItem("8", "Скасувати останню дію (Undo)");
            ConsoleUI.PrintMenuItem("9", "Історія сповіщень");
            ConsoleUI.PrintMenuItem("10", "Фільтр студентів за курсом");
            ConsoleUI.PrintMenuItem("11", "Видалити студента");
            ConsoleUI.PrintMenuItem("0", "Вийти");
            Console.WriteLine($"\nПоточна система оцінювання: {_gradeStrategy.Name}");
            Console.Write("\n> Виберіть опцію: ");
        }

        private static void CreateStudent()
        {
            ConsoleUI.PrintSubHeader("Створення нового студента");

            Console.WriteLine("Доступні типи студентів:");
            var types = (StudentFactory.StudentType[])Enum.GetValues(typeof(StudentFactory.StudentType));
            for (int i = 0; i < types.Length; i++)
            {
                ConsoleUI.PrintMenuItem((i + 1).ToString(),
                    StudentFactory.GetTypeDisplayName(types[i]));
            }
            Console.WriteLine();

            string choiceStr = ConsoleUI.Prompt($"Виберіть тип (1-{types.Length})");
            if (!int.TryParse(choiceStr, out int idx) || idx < 1 || idx > types.Length)
            {
                ConsoleUI.PrintError("Невірний вибір типу студента");
                return;
            }

            var student = _studentFactory.CreateStudent(types[idx - 1]);

            string name = ConsoleUI.Prompt("Введіть ім'я");
            if (string.IsNullOrWhiteSpace(name))
            {
                ConsoleUI.PrintError("Ім'я не може бути порожнім");
                return;
            }
            student.Name = name.Trim();

            string surname = ConsoleUI.Prompt("Введіть прізвище");
            if (string.IsNullOrWhiteSpace(surname))
            {
                ConsoleUI.PrintError("Прізвище не може бути порожнім");
                return;
            }
            student.Surname = surname.Trim();

            string courseStr = ConsoleUI.Prompt("Введіть курс");
            if (!int.TryParse(courseStr, out int course) || course < 1 || course > 6)
            {
                ConsoleUI.PrintError("Курс має бути числом від 1 до 6");
                return;
            }
            student.Course = course;

            _studentManager.AddStudent(student);
            _notifier.NotifyObservers(student, "Створено нового студента");

            ConsoleUI.PrintSuccess($"Студент '{student.Name} {student.Surname}' створений з ID: {student.Id}");
        }

        private static void AddGradeToStudent()
        {
            ConsoleUI.PrintSubHeader("Додавання оцінки");

            var students = _studentManager.GetAllStudents();
            if (students.Count == 0)
            {
                ConsoleUI.PrintInfo("Немає студентів. Спочатку створіть студента.");
                return;
            }

            ConsoleUI.PrintStudentsTable(students, _gradeStrategy);
            string id = ConsoleUI.Prompt("Введіть ID студента");
            var student = _studentManager.GetStudentById(id);
            if (student == null)
            {
                ConsoleUI.PrintError($"Студента з ID '{id}' не знайдено");
                return;
            }

            string gradeStr = ConsoleUI.Prompt("Введіть оцінку (0-100)");
            if (!int.TryParse(gradeStr, out int grade) || grade < 0 || grade > 100)
            {
                ConsoleUI.PrintError("Оцінка має бути числом від 0 до 100");
                return;
            }

            var command = new AddGradeCommand(student, grade);
            _commandHistory.ExecuteCommand(command);
            _studentManager.SaveChanges();
            _notifier.NotifyObservers(student, $"Додано оцінку: {grade}");

            ConsoleUI.PrintSuccess($"Оцінку {grade} додано. Новий середній бал: {student.CalculateAverageGrade():F2}");
        }

        private static void ShowStudentList()
        {
            ConsoleUI.PrintSubHeader("Список студентів");

            var students = _studentManager.GetAllStudents();

            var iterator = new StudentIterator(students);
            int count = 0;
            while (iterator.HasNext())
            {
                iterator.Next();
                count++;
            }

            iterator.Reset();
            ConsoleUI.PrintStudentsTable(students, _gradeStrategy);
        }

        private static void ShowStudentDetails()
        {
            ConsoleUI.PrintSubHeader("Деталі студента");

            var students = _studentManager.GetAllStudents();
            if (students.Count == 0)
            {
                ConsoleUI.PrintInfo("Немає студентів");
                return;
            }

            ConsoleUI.PrintStudentsTable(students, _gradeStrategy);
            string id = ConsoleUI.Prompt("Введіть ID студента");
            var student = _studentManager.GetStudentById(id);
            if (student == null)
            {
                ConsoleUI.PrintError($"Студента з ID '{id}' не знайдено");
                return;
            }

            ConsoleUI.PrintStudentDetails(student, _gradeStrategy);
        }

        private static void ShowTotalAverageGrade()
        {
            ConsoleUI.PrintSubHeader("Середній бал по групі");

            decimal avg = _studentManager.CalculateTotalAverageGrade();
            int count = _studentManager.GetAllStudents().Count;

            Console.WriteLine($"Кількість студентів: {count}");
            Console.WriteLine($"Середній бал:        {avg:F2}");
            if (count > 0)
                Console.WriteLine($"Загальний рейтинг:   {_gradeStrategy.EvaluatePerformance(avg)}");
        }

        private static void ChangeGradeEvaluationStrategy()
        {
            ConsoleUI.PrintSubHeader("Вибір системи оцінювання");

            Console.WriteLine("Доступні системи:");
            for (int i = 0; i < AvailableStrategies.Count; i++)
            {
                ConsoleUI.PrintMenuItem((i + 1).ToString(), AvailableStrategies[i].Name);
            }
            Console.WriteLine();

            string choiceStr = ConsoleUI.Prompt($"Виберіть систему (1-{AvailableStrategies.Count})");
            if (!int.TryParse(choiceStr, out int idx) || idx < 1 || idx > AvailableStrategies.Count)
            {
                ConsoleUI.PrintError("Невірний вибір");
                return;
            }

            _gradeStrategy = AvailableStrategies[idx - 1];
            ConsoleUI.PrintSuccess($"Обрано систему: {_gradeStrategy.Name}");
        }

        private static void ChangeStudentCourse()
        {
            ConsoleUI.PrintSubHeader("Зміна курсу студента");

            var students = _studentManager.GetAllStudents();
            if (students.Count == 0)
            {
                ConsoleUI.PrintInfo("Немає студентів");
                return;
            }

            ConsoleUI.PrintStudentsTable(students, _gradeStrategy);
            string id = ConsoleUI.Prompt("Введіть ID студента");
            var student = _studentManager.GetStudentById(id);
            if (student == null)
            {
                ConsoleUI.PrintError($"Студента з ID '{id}' не знайдено");
                return;
            }

            string courseStr = ConsoleUI.Prompt("Введіть новий курс (1-6)");
            if (!int.TryParse(courseStr, out int newCourse) || newCourse < 1 || newCourse > 6)
            {
                ConsoleUI.PrintError("Курс має бути від 1 до 6");
                return;
            }

            var command = new ChangeCourseCommand(student, newCourse);
            _commandHistory.ExecuteCommand(command);
            _studentManager.SaveChanges();
            _notifier.NotifyObservers(student, $"Курс змінено на {newCourse}");

            ConsoleUI.PrintSuccess($"Курс студента змінено на {newCourse}");
        }

        private static void UndoLastCommand()
        {
            ConsoleUI.PrintSubHeader("Скасування останньої дії");

            if (_commandHistory.Count == 0)
            {
                ConsoleUI.PrintInfo("Немає дій для скасування");
                return;
            }

            string description = _commandHistory.Undo();
            _studentManager.SaveChanges();
            ConsoleUI.PrintSuccess($"Скасовано: {description}");
        }

        private static void ShowNotificationHistory()
        {
            ConsoleUI.PrintSubHeader("Історія сповіщень");

            var history = _historyObserver.GetHistory();
            if (history.Count == 0)
            {
                ConsoleUI.PrintInfo("Історія порожня");
                return;
            }

            foreach (var entry in history)
                Console.WriteLine($"  {entry}");

            Console.WriteLine($"\nВсього записів: {history.Count}");
        }

        private static void FilterStudents()
        {
            ConsoleUI.PrintSubHeader("Фільтр студентів за курсом");

            string courseStr = ConsoleUI.Prompt("Введіть курс для фільтрації (1-6)");
            if (!int.TryParse(courseStr, out int course) || course < 1 || course > 6)
            {
                ConsoleUI.PrintError("Невірний курс");
                return;
            }

            var iterator = new FilteredStudentIterator(
                _studentManager.GetAllStudents(),
                s => s.Course == course);

            var filtered = new List<Student>();
            while (iterator.HasNext())
                filtered.Add(iterator.Next());

            Console.WriteLine($"\nЗнайдено {filtered.Count} студент(а/ів) на курсі {course}:");
            ConsoleUI.PrintStudentsTable(filtered, _gradeStrategy);
        }

        private static void RemoveStudent()
        {
            ConsoleUI.PrintSubHeader("Видалення студента");

            var students = _studentManager.GetAllStudents();
            if (students.Count == 0)
            {
                ConsoleUI.PrintInfo("Немає студентів");
                return;
            }

            ConsoleUI.PrintStudentsTable(students, _gradeStrategy);
            string id = ConsoleUI.Prompt("Введіть ID студента для видалення");
            var student = _studentManager.GetStudentById(id);
            if (student == null)
            {
                ConsoleUI.PrintError($"Студента з ID '{id}' не знайдено");
                return;
            }

            string confirm = ConsoleUI.Prompt($"Підтвердіть видалення '{student.Name} {student.Surname}' (так/ні)");
            if (confirm?.Trim().ToLower() != "так" && confirm?.Trim().ToLower() != "y")
            {
                ConsoleUI.PrintInfo("Операцію скасовано");
                return;
            }

            if (_studentManager.RemoveStudent(id))
            {
                _notifier.NotifyObservers(student, "Студента видалено з системи");
                ConsoleUI.PrintSuccess("Студента видалено");
            }
            else
            {
                ConsoleUI.PrintError("Не вдалося видалити студента");
            }
        }
    }
}
