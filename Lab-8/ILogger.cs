using System;
using System.Collections.Generic;
using System.IO;

namespace Lab08.Logging
{
    // Інтерфейс логування (DIP)
    public interface ILogger
    {
        void LogInformation(string message);
        void LogError(string message);
        List<string> GetLogs();
        void ClearLogs();
    }

    // Логер-Singleton з виводом у консоль
    public class ConsoleLogger : ILogger
    {
        private static ConsoleLogger _instance;
        private static readonly object _lock = new object();
        private List<string> _logs = new List<string>();

        private ConsoleLogger() { }

        // Double-check locking для потокобезпеки
        public static ConsoleLogger Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new ConsoleLogger();
                        }
                    }
                }
                return _instance;
            }
        }

        public void LogInformation(string message)
        {
            string logEntry = $"[INFO]  {DateTime.Now:HH:mm:ss}: {message}";
            _logs.Add(logEntry);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(logEntry);
            Console.ResetColor();
        }

        public void LogError(string message)
        {
            string logEntry = $"[ERROR] {DateTime.Now:HH:mm:ss}: {message}";
            _logs.Add(logEntry);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(logEntry);
            Console.ResetColor();
        }

        public List<string> GetLogs()
        {
            return new List<string>(_logs);
        }

        public void ClearLogs()
        {
            _logs.Clear();
            LogInformation("Журнал логів було очищено");
        }
    }

    // Альтернативна реалізація - логування у файл
    public class FileLogger : ILogger
    {
        private readonly string _filePath;
        private List<string> _logs = new List<string>();

        public FileLogger(string filePath)
        {
            _filePath = filePath;
        }

        public void LogInformation(string message)
        {
            string entry = $"[INFO]  {DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}";
            _logs.Add(entry);
            File.AppendAllText(_filePath, entry + Environment.NewLine);
        }

        public void LogError(string message)
        {
            string entry = $"[ERROR] {DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}";
            _logs.Add(entry);
            File.AppendAllText(_filePath, entry + Environment.NewLine);
        }

        public List<string> GetLogs() => new List<string>(_logs);
        public void ClearLogs() => _logs.Clear();
    }
}
