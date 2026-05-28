using System;
using System.Linq;
using Практика1;

namespace Практика1
{
    class Program
    {
        static void Main()
        {
            var group = new StudentGroup { GroupName = "К-410", Specialty = "Комп'ютерні науки", Course = 4 };
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine($"=== Система управління групою {group.GroupName} ===");
                Console.WriteLine("1. Додати студента");
                Console.WriteLine("2. Видалити студента");
                Console.WriteLine("3. Вивести всіх студентів (з пагінацією)");
                Console.WriteLine("4. Пошук студента");
                Console.WriteLine("5. Редагування даних студента (додати оцінку)");
                Console.WriteLine("6. Відмінники / Боржники (< 60)");
                Console.WriteLine("7. Статистика групи");
                Console.WriteLine("8. Зберегти у файл");
                Console.WriteLine("9. Завантажити з файлу");
                Console.WriteLine("0. Вийти");
                Console.Write("Оберіть дію: ");

                string choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1": AddStudentUi(group); break;
                        case "2": RemoveStudentUi(group); break;
                        case "3": ShowAllPaginated(group); break;
                        case "4": SearchStudentUi(group); break;
                        case "5": EditStudentUi(group); break;
                        case "6": ShowExcellentAndFailing(group); break;
                        case "7": ShowGroupStats(group); break;
                        case "8": group.SaveToFile("group_data.json"); break;
                        case "9": group.LoadFromFile("group_data.json"); break;
                        case "0": exit = true; break;
                        default: Console.WriteLine("Невірний вибір."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }

                if (!exit)
                {
                    Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                    Console.ReadKey();
                }
            }
        }

        static void AddStudentUi(StudentGroup group)
        {
            Console.Write("ПІБ: ");
            string name = Console.ReadLine();
            Console.Write("Номер заліковки (8 цифр): ");
            string record = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();

            var student = new Student
            {
                FullName = name,
                RecordBookNumber = record,
                PersonalEmail = email
            };

            Console.Write("Рік народження: ");
            int year = int.Parse(Console.ReadLine());
            Console.Write("Місяць народження: ");
            int month = int.Parse(Console.ReadLine());
            Console.Write("День народження: ");
            int day = int.Parse(Console.ReadLine());

            student.DateOfBirth = new DateTime(year, month, day);
            group.AddStudent(student);
            Console.WriteLine("Студента успішно додано.");
        }

        static void RemoveStudentUi(StudentGroup group)
        {
            Console.Write("Введіть номер заліковки для видалення: ");
            group.RemoveStudent(Console.ReadLine());
            Console.WriteLine("Виконано.");
        }

        static void ShowAllPaginated(StudentGroup group)
        {
            var students = group.GetAllStudents();
            if (students.Count == 0)
            {
                Console.WriteLine("Група порожня.");
                return;
            }

            int pageSize = 10;
            int page = 0;
            int totalPages = (int)Math.Ceiling(students.Count / (double)pageSize);

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"--- Список студентів (Сторінка {page + 1} з {totalPages}) ---");

                var pagedStudents = students.Skip(page * pageSize).Take(pageSize).ToList();
                foreach (var s in pagedStudents)
                {
                    Console.WriteLine($"[{s.RecordBookNumber}] {s.FullName} - Бал: {s.AverageGrade}");
                }

                Console.WriteLine("\n[N] Наступна сторінка | [P] Попередня сторінка | [Q] Вийти");
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.N && page < totalPages - 1) page++;
                else if (key == ConsoleKey.P && page > 0) page--;
                else if (key == ConsoleKey.Q || key == ConsoleKey.Escape) break;
            }
        }

        static void SearchStudentUi(StudentGroup group)
        {
            Console.WriteLine("Шукати за: 1. ПІБ  2. Заліковкою");
            string choice = Console.ReadLine();
            Console.Write("Введіть запит: ");
            string query = Console.ReadLine();

            if (choice == "1")
            {
                var students = group.FindStudent(query);
                if (students.Any()) foreach (var s in students) s.ShowDetailedInfo();
                else Console.WriteLine("Нікого не знайдено.");
            }
            else if (choice == "2")
            {
                var s = group.FindStudentByRecordBook(query);
                if (s != null) s.ShowDetailedInfo();
                else Console.WriteLine("Студента не знайдено.");
            }
        }

        static void EditStudentUi(StudentGroup group)
        {
            Console.Write("Введіть номер заліковки студента: ");
            var student = group.FindStudentByRecordBook(Console.ReadLine());

            if (student == null)
            {
                Console.WriteLine("Студента не знайдено.");
                return;
            }

            Console.Write("Введіть назву предмета: ");
            string subject = Console.ReadLine();
            Console.Write("Введіть оцінку (0-100): ");
            if (double.TryParse(Console.ReadLine(), out double grade))
            {
                student.SetManualGrade(grade, subject);
                Console.WriteLine($"Оцінку додано. Новий середній бал: {student.AverageGrade}");
            }
        }

        static void ShowExcellentAndFailing(StudentGroup group)
        {
            Console.WriteLine("--- Відмінники (>= 90) ---");
            foreach (var s in group.GetExcellentStudents()) Console.WriteLine($"{s.FullName} - {s.AverageGrade}");

            Console.WriteLine("\n--- Боржники (< 60) ---");
            foreach (var s in group.GetFailingStudents()) Console.WriteLine($"{s.FullName} - {s.AverageGrade}");
        }

        static void ShowGroupStats(StudentGroup group)
        {
            Console.WriteLine($"--- Статистика групи {group.GroupName} ---");
            Console.WriteLine($"Кількість студентів: {group.GroupSize}");
            Console.WriteLine($"Середній бал групи: {group.AverageGroupGrade}");

            if (group.GroupSize > 0)
            {
                int exc = group.GetExcellentStudents().Count;
                double percent = (double)exc / group.GroupSize * 100;
                Console.WriteLine($"Відсоток відмінників: {Math.Round(percent, 2)}%");
            }
        }
    }
}