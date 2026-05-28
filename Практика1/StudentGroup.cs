using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Практика1;

namespace Практика1
{
    public class StudentGroup
    {
        private List<Student> _students = new();

        public string GroupName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public int Course { get; set; }

        public int GroupSize => _students.Count;

        public double AverageGroupGrade =>
            _students.Count == 0 ? 0 : Math.Round(_students.Average(s => s.AverageGrade), 2);

        public void AddStudent(Student s)
        {
            if (_students.Any(x => x.RecordBookNumber == s.RecordBookNumber))
                throw new InvalidOperationException("Студент з таким номером вже існує!");

            _students.Add(s);
        }

        public void RemoveStudent(string recordBookNumber)
        {
            _students.RemoveAll(s => s.RecordBookNumber == recordBookNumber);
        }

        public List<Student> FindStudent(string query)
        {
            return _students
                .Where(s => s.FullName.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public Student? FindStudentByRecordBook(string recordBookNumber)
        {
            return _students.FirstOrDefault(s => s.RecordBookNumber == recordBookNumber);
        }

        public List<Student> GetExcellentStudents() =>
            _students.Where(s => s.IsExcellent()).ToList();

        public List<Student> GetFailingStudents() =>
            _students.Where(s => s.IsFailing()).ToList();

        public List<Student> GetStudentsByStatus(StudentStatus status) =>
            _students.Where(s => s.Status == status).ToList();

        public List<Student> GetAllStudents() => _students.ToList();

        public void SaveToFile(string path)
        {
            var data = new GroupDto
            {
                GroupName = GroupName,
                Specialty = Specialty,
                Course = Course,
                Students = _students
            };

            File.WriteAllText(path, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine("Групу збережено у файл.");
        }

        public void LoadFromFile(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не знайдено.");
                return;
            }

            var data = JsonSerializer.Deserialize<GroupDto>(File.ReadAllText(path));

            if (data != null)
            {
                GroupName = data.GroupName;
                Specialty = data.Specialty;
                Course = data.Course;
                _students = data.Students ?? new List<Student>();
                Console.WriteLine("Групу завантажено з файлу.");
            }
        }

        private class GroupDto
        {
            public string GroupName { get; set; } = string.Empty;
            public string Specialty { get; set; } = string.Empty;
            public int Course { get; set; }
            public List<Student> Students { get; set; } = new();
        }
    }
}