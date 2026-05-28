using System;
using System.Collections.Generic;
using System.Linq;

namespace Практика1
{
    public enum StudentStatus
    {
        Active,
        AcademicLeave,
        Expelled,
        Graduated
    }

    public class GradeJournal
    {
        public Dictionary<string, double> Grades { get; set; } = new();

        public void AddOrUpdateGrade(string subject, double grade)
        {
            if (grade < 0 || grade > 100)
                throw new ArgumentOutOfRangeException(nameof(grade), "Оцінка має бути від 0 до 100.");

            Grades[subject] = grade;
        }

        public double RecalculateAverage()
        {
            if (Grades.Count == 0) return 0;
            return Math.Round(Grades.Values.Average(), 2);
        }
    }
}