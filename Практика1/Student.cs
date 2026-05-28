using System;
using System.Net.Mail;
using System.Text.Json.Serialization;
using Практика1;

namespace Практика1
{
    public class Student
    {
        private string _fullName;
        private string _recordBookNumber;
        private double _averageGrade;
        private string _personalEmail;
        private DateTime _dateOfBirth;

        public required string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 5)
                    throw new ArgumentException("ПІБ не може бути порожнім і має містити мінімум 5 символів.");
                _fullName = value.Trim();
            }
        }

        public required string RecordBookNumber
        {
            get => _recordBookNumber;
            init
            {
                if (value?.Length != 8 || !long.TryParse(value, out _))
                    throw new ArgumentException("Номер залікової книжки має бути 8-значним числом.");
                _recordBookNumber = value;
            }
        }

        public double AverageGrade
        {
            get => _averageGrade;
            private set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentOutOfRangeException(nameof(AverageGrade), "Середній бал має бути від 0 до 100.");
                _averageGrade = Math.Round(value, 2);
            }
        }

        public string PersonalEmail
        {
            get => _personalEmail;
            set
            {
                try
                {
                    var addr = new MailAddress(value);
                    _personalEmail = addr.Address;
                }
                catch
                {
                    throw new ArgumentException("Некоректний формат email.");
                }
            }
        }

        public DateTime DateOfBirth
        {
            get => _dateOfBirth;
            set
            {
                if (value >= DateTime.Today)
                    throw new ArgumentException("Дата народження не може бути в майбутньому.");
                _dateOfBirth = value;
            }
        }

        public int Age
        {
            get
            {
                var today = DateTime.Today;
                int age = today.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        public DateTime EnrollmentDate { get; init; } = DateTime.Today;

        public string Notes { get; set; } = "Немає нотаток";

        [JsonInclude]
        public StudentStatus Status { get; private set; } = StudentStatus.Active;

        public GradeJournal Journal { get; set; } = new();

        public void SetManualGrade(double grade, string subject = "General")
        {
            Journal.AddOrUpdateGrade(subject, grade);
            AverageGrade = Journal.RecalculateAverage();
        }

        public void ChangeStatus(StudentStatus newStatus) => Status = newStatus;

        public bool IsExcellent() => AverageGrade >= 90;

        public bool IsFailing() => AverageGrade < 60;

        public int GetYearsToGraduation()
        {
            int yearsStudied = DateTime.Today.Year - EnrollmentDate.Year;
            int remaining = 4 - yearsStudied;
            return remaining > 0 ? remaining : 0;
        }

        public void ShowDetailedInfo()
        {
            Console.WriteLine($"\n--- Студент: {FullName} ---");
            Console.WriteLine($"Залікова книжка: {RecordBookNumber}");
            Console.WriteLine($"Вік: {Age} (Народився: {DateOfBirth:dd.MM.yyyy})");
            Console.WriteLine($"Email: {PersonalEmail}");
            Console.WriteLine($"Статус: {Status}, Дата зарахування: {EnrollmentDate:dd.MM.yyyy}");
            Console.WriteLine($"Середній бал: {AverageGrade}");
            Console.WriteLine($"Нотатки: {Notes}");

            if (Journal.Grades.Count > 0)
            {
                Console.WriteLine("Оцінки по предметах:");
                foreach (var grade in Journal.Grades)
                {
                    Console.WriteLine($" - {grade.Key}: {grade.Value}");
                }
            }
        }
    }
}