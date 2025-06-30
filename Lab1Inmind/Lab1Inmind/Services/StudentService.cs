// Services/StudentService.cs
using Lab1Inmind.Models;

namespace Lab1Inmind.Services
{
    public class StudentService : IStudentService
    {
        public List<Student> GetAll()
        {
            return DataStore.Students;
        }

        public Student GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID must be greater than zero.");

            var student = DataStore.Students.Find(x => x.Id == id);
            if (student == null)
                throw new KeyNotFoundException($"Student with ID {id} not found.");

            return student;
        }

        public List<Student> SearchByName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Search value cannot be empty.");

            var students = DataStore.Students
                .Where(x => x.Name.Contains(value, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return students;
        }

        public Student ChangeName(int id, string name)
        {
            if (id <= 0)
                throw new ArgumentException("ID must be greater than zero.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name can't be empty.");

            var student = DataStore.Students.Find(x => x.Id == id);
            if (student == null)
                throw new KeyNotFoundException($"Student with ID {id} not found.");

            student.Name = name;
            return student;
        }

        public Student DeleteStudent(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID must be greater than zero.");

            var student = DataStore.Students.Find(x => x.Id == id);
            if (student == null)
                throw new KeyNotFoundException($"Student with ID {id} not found.");

            DataStore.Students.Remove(student);
            return student;
        }
    }
}
