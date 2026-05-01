using System.Collections.Generic;
using Lab09.Models;

namespace Lab09.Iterators
{
    // Ітератор для перегляду колекції студентів (Iterator)
    public class StudentIterator
    {
        private readonly List<Student> _students;
        private int _currentIndex;

        public StudentIterator(List<Student> students)
        {
            _students = students;
            _currentIndex = 0;
        }

        public bool HasNext()
        {
            return _currentIndex < _students.Count;
        }

        public Student Next()
        {
            if (!HasNext()) return null;
            return _students[_currentIndex++];
        }

        public void Reset()
        {
            _currentIndex = 0;
        }
    }

    // Ітератор з фільтрацією за предикатом
    public class FilteredStudentIterator
    {
        private readonly List<Student> _students;
        private readonly System.Func<Student, bool> _predicate;
        private int _currentIndex;

        public FilteredStudentIterator(List<Student> students, System.Func<Student, bool> predicate)
        {
            _students = students;
            _predicate = predicate;
            _currentIndex = 0;
        }

        public bool HasNext()
        {
            while (_currentIndex < _students.Count && !_predicate(_students[_currentIndex]))
                _currentIndex++;
            return _currentIndex < _students.Count;
        }

        public Student Next()
        {
            if (!HasNext()) return null;
            return _students[_currentIndex++];
        }

        public void Reset()
        {
            _currentIndex = 0;
        }
    }
}
