using System.Collections.Generic;
using Lab09.Models;

namespace Lab09.Commands
{
    // Інтерфейс команди (Command pattern)
    public interface IStudentCommand
    {
        void Execute();
        void Undo();
        string Description { get; }
    }

    public class AddGradeCommand : IStudentCommand
    {
        private readonly Student _student;
        private readonly int _grade;
        private bool _wasExecuted;

        public string Description => $"Додано оцінку {_grade} студенту {_student.Name} {_student.Surname}";

        public AddGradeCommand(Student student, int grade)
        {
            _student = student;
            _grade = grade;
        }

        public void Execute()
        {
            _student.Grades.Add(_grade);
            _wasExecuted = true;
        }

        // Видаляємо саме останню оцінку, щоб не зачепити однакову раніше додану
        public void Undo()
        {
            if (!_wasExecuted) return;
            if (_student.Grades.Count > 0 && _student.Grades[_student.Grades.Count - 1] == _grade)
            {
                _student.Grades.RemoveAt(_student.Grades.Count - 1);
                _wasExecuted = false;
            }
        }
    }

    public class ChangeCourseCommand : IStudentCommand
    {
        private readonly Student _student;
        private readonly int _newCourse;
        // Зберігаємо старе значення для Undo
        private int _oldCourse;

        public string Description => $"Курс студента {_student.Name} {_student.Surname} змінено на {_newCourse}";

        public ChangeCourseCommand(Student student, int newCourse)
        {
            _student = student;
            _newCourse = newCourse;
        }

        public void Execute()
        {
            _oldCourse = _student.Course;
            _student.Course = _newCourse;
        }

        public void Undo()
        {
            _student.Course = _oldCourse;
        }
    }

    public class CommandHistory
    {
        private readonly Stack<IStudentCommand> _history = new Stack<IStudentCommand>();

        public void ExecuteCommand(IStudentCommand command)
        {
            command.Execute();
            _history.Push(command);
        }

        public string Undo()
        {
            if (_history.Count == 0) return null;
            var command = _history.Pop();
            command.Undo();
            return command.Description;
        }

        public int Count => _history.Count;

        public List<string> GetHistoryDescriptions()
        {
            var list = new List<string>();
            foreach (var cmd in _history) list.Add(cmd.Description);
            return list;
        }
    }
}
