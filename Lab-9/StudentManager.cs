using System.Collections.Generic;
using System.Linq;
using Lab09.Models;
using Lab09.Storage;

namespace Lab09.Services
{
    // Центральний клас управління студентами (SRP)
    public class StudentManager
    {
        private List<Student> _students;
        private readonly IStudentStorage _storage;

        public StudentManager(IStudentStorage storage = null)
        {
            _storage = storage;

            if (_storage != null)
                _students = _storage.Load();
            else
                _students = new List<Student>();
        }

        public void AddStudent(Student student)
        {
            _students.Add(student);
            SaveChanges();
        }

        public bool RemoveStudent(string id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) return false;
            _students.Remove(student);
            SaveChanges();
            return true;
        }

        public Student GetStudentById(string id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public List<Student> GetAllStudents()
        {
            return new List<Student>(_students);
        }

        public decimal CalculateTotalAverageGrade()
        {
            return _students.Any()
                ? _students.Average(s => s.CalculateAverageGrade())
                : 0;
        }

        public void SaveChanges()
        {
            _storage?.Save(_students);
        }
    }
}
