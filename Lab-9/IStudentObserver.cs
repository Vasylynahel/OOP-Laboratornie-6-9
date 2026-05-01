using System;
using System.Collections.Generic;
using System.IO;
using Lab09.Models;

namespace Lab09.Observers
{
    // Інтерфейс спостерігача (Observer)
    public interface IStudentObserver
    {
        void Update(Student student, string message);
    }

    // Диспетчер сповіщень
    public class StudentStatusNotifier
    {
        private readonly List<IStudentObserver> _observers = new List<IStudentObserver>();

        public void AddObserver(IStudentObserver observer)
        {
            if (observer != null && !_observers.Contains(observer))
                _observers.Add(observer);
        }

        public void RemoveObserver(IStudentObserver observer)
        {
            _observers.Remove(observer);
        }

        public void NotifyObservers(Student student, string message)
        {
            var snapshot = new List<IStudentObserver>(_observers);
            foreach (var observer in snapshot)
            {
                observer.Update(student, message);
            }
        }
    }

    public class ConsoleNotificationObserver : IStudentObserver
    {
        public void Update(Student student, string message)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"  [СПОВІЩЕННЯ] {student.Name} {student.Surname}: {message}");
            Console.ResetColor();
        }
    }

    // Спостерігач з логуванням у файл
    public class FileLogObserver : IStudentObserver
    {
        private readonly string _filePath;

        public FileLogObserver(string filePath)
        {
            _filePath = filePath;
        }

        public void Update(Student student, string message)
        {
            try
            {
                string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {student.Name} {student.Surname}: {message}";
                File.AppendAllText(_filePath, entry + Environment.NewLine);
            }
            catch
            {
            }
        }
    }

    public class InMemoryHistoryObserver : IStudentObserver
    {
        private readonly List<string> _history = new List<string>();

        public void Update(Student student, string message)
        {
            string entry = $"[{DateTime.Now:HH:mm:ss}] {student.Name} {student.Surname}: {message}";
            _history.Add(entry);
        }

        public List<string> GetHistory() => new List<string>(_history);

        public void Clear() => _history.Clear();
    }
}
