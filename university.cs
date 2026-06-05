using System;
using System.Collections.Generic;
using System.Linq;

// 5.3. Университет
// Сущности: Студенты (Students), Группы (Groups), Предметы (Courses), Успеваемость (Progress)
// Функции: Добавление сущностей, редактирование успеваемости,
//          средний балл студента, средний балл по группе

namespace UniversityApp
{
    class Student
    {
        private string fullName;
        private string studentId;  // Номер зачетной книжки
        private Group group;

        public Student(string fullName, string studentId, Group group)
        {
            this.fullName = fullName;
            this.studentId = studentId;
            this.group = group;
        }

        public string FullName { get { return fullName; } }
        public string StudentId { get { return studentId; } }
        public Group Group { get { return group; } set { group = value; } }

        public override string ToString()
        {
            return $"{fullName} (№{studentId})";
        }
    }

    // Класс "Группа"
    class Group
    {
        private string groupName;
        private int yearOfStudy;      // Курс
        private List<Student> students;

        public Group(string groupName, int yearOfStudy)
        {
            this.groupName = groupName;
            this.yearOfStudy = yearOfStudy;
            this.students = new List<Student>();
        }

        public string GroupName { get { return groupName; } }
        public int YearOfStudy { get { return yearOfStudy; } }
        public List<Student> Students { get { return students; } }

        public void AddStudent(Student student)
        {
            if (!students.Contains(student))
                students.Add(student);
        }

        public override string ToString()
        {
            return $"{groupName} ({yearOfStudy} курс)";
        }
    }

    class Course
    {
        private string courseName;
        private int credits;     // Кредитные часы

        public Course(string courseName, int credits)
        {
            this.courseName = courseName;
            this.credits = credits;
        }

        public string CourseName { get { return courseName; } }
        public int Credits { get { return credits; } }

        public override string ToString()
        {
            return $"{courseName} ({credits} з.е.)";
        }
    }

    class Grade
    {
        private Student student;
        private Course course;
        private int score;        // Оценка (2,3,4,5)
        private DateTime date;

        public Grade(Student student, Course course, int score, DateTime date)
        {
            this.student = student;
            this.course = course;
            this.score = score;
            this.date = date;
        }

        public Student Student { get { return student; } }
        public Course Course { get { return course; } }
        public int Score { get { return score; } set { score = value; } }
        public DateTime Date { get { return date; } }

        public string GetLetterGrade()
        {
            switch (score)
            {
                case 2: return "неудовлетворительно";
                case 3: return "удовлетворительно";
                case 4: return "хорошо";
                case 5: return "отлично";
                default: return "не оценено";
            }
        }
    }

    class StudentProgress
    {
        private Student student;
        private List<Grade> grades;

        public StudentProgress(Student student)
        {
            this.student = student;
            this.grades = new List<Grade>();
        }

        public Student Student { get { return student; } }
        public List<Grade> Grades { get { return grades; } }

        public void AddGrade(Grade grade)
        {
            if (grade.Student == student)
                grades.Add(grade);
        }

        public double GetAverageScore()
        {
            if (grades.Count == 0) return 0;
            double sum = 0;
            foreach (Grade g in grades)
                sum += g.Score;
            return sum / grades.Count;
        }

        public void ShowProgress()
        {
            Console.WriteLine($"\n=== Успеваемость студента: {student.FullName} ===");
            if (grades.Count == 0)
            {
                Console.WriteLine("Нет оценок.");
                return;
            }
            foreach (Grade g in grades)
            {
                Console.WriteLine($"  {g.Course.CourseName}: {g.Score} ({g.GetLetterGrade()}) - {g.Date.ToShortDateString()}");
            }
            Console.WriteLine($"Средний балл: {GetAverageScore():F2}");
        }
    }

    class University
    {
        static Dictionary<string, Student> students;           // Студенты по ФИО
        static Dictionary<string, Group> groups;               // Группы по названию
        static Dictionary<string, Course> courses;             // Предметы по названию
        static Dictionary<Student, StudentProgress> progress;  // Успеваемость студентов
        static List<Grade> allGrades;                          // Все оценки

        static University()
        {
            students = new Dictionary<string, Student>();
            groups = new Dictionary<string, Group>();
            courses = new Dictionary<string, Course>();
            progress = new Dictionary<Student, StudentProgress>();
            allGrades = new List<Grade>();
        }

        static void AddGroup(string groupName, int yearOfStudy)
        {
            if (!groups.ContainsKey(groupName))
            {
                Group g = new Group(groupName, yearOfStudy);
                groups.Add(groupName, g);
                Console.WriteLine($"Группа \"{groupName}\" добавлена.");
            }
            else
            {
                Console.WriteLine($"Группа \"{groupName}\" уже существует.");
            }
        }

        static void AddGroupInteractive()
        {
            Console.Write("Введите название группы: ");
            string name = Console.ReadLine();
            Console.Write("Введите номер курса (1-4): ");
            int year = int.Parse(Console.ReadLine());
            AddGroup(name, year);
        }

        static void AddStudent(string fullName, string studentId, string groupName)
        {
            if (!groups.ContainsKey(groupName))
            {
                Console.WriteLine($"Группа \"{groupName}\" не существует. Сначала создайте группу.");
                return;
            }
            if (students.ContainsKey(fullName))
            {
                Console.WriteLine($"Студент {fullName} уже существует.");
                return;
            }

            Group group = groups[groupName];
            Student student = new Student(fullName, studentId, group);
            students.Add(fullName, student);
            group.AddStudent(student);
            progress.Add(student, new StudentProgress(student));
            Console.WriteLine($"Студент {fullName} добавлен в группу \"{groupName}\".");
        }

        static void AddStudentInteractive()
        {
            Console.Write("Введите ФИО студента: ");
            string name = Console.ReadLine();
            Console.Write("Введите номер зачетной книжки: ");
            string id = Console.ReadLine();
            Console.Write("Введите название группы: ");
            string group = Console.ReadLine();
            AddStudent(name, id, group);
        }

        static void AddCourse(string courseName, int credits)
        {
            if (!courses.ContainsKey(courseName))
            {
                Course c = new Course(courseName, credits);
                courses.Add(courseName, c);
                Console.WriteLine($"Предмет \"{courseName}\" добавлен.");
            }
            else
            {
                Console.WriteLine($"Предмет \"{courseName}\" уже существует.");
            }
        }

        static void AddCourseInteractive()
        {
            Console.Write("Введите название предмета: ");
            string name = Console.ReadLine();
            Console.Write("Введите количество кредитов: ");
            int credits = int.Parse(Console.ReadLine());
            AddCourse(name, credits);
        }

        static void AddGrade(string studentName, string courseName, int score, DateTime date)
        {
            if (!students.ContainsKey(studentName))
            {
                Console.WriteLine($"Студент {studentName} не найден.");
                return;
            }
            if (!courses.ContainsKey(courseName))
            {
                Console.WriteLine($"Предмет {courseName} не найден.");
                return;
            }
            if (score < 2 || score > 5)
            {
                Console.WriteLine("Оценка должна быть от 2 до 5.");
                return;
            }

            Student student = students[studentName];
            Course course = courses[courseName];
            Grade grade = new Grade(student, course, score, date);
            allGrades.Add(grade);
            progress[student].AddGrade(grade);
            Console.WriteLine($"Студенту {studentName} по предмету \"{courseName}\" поставлена оценка {score}.");
        }

        static void AddGradeInteractive()
        {
            Console.Write("Введите ФИО студента: ");
            string student = Console.ReadLine();
            Console.Write("Введите название предмета: ");
            string course = Console.ReadLine();
            Console.Write("Введите оценку (2,3,4,5): ");
            int score = int.Parse(Console.ReadLine());
            AddGrade(student, course, score, DateTime.Today);
        }

        static void EditGrade(string studentName, string courseName, int newScore)
        {
            foreach (Grade g in allGrades)
            {
                if (g.Student.FullName == studentName && g.Course.CourseName == courseName)
                {
                    if (newScore >= 2 && newScore <= 5)
                    {
                        g.Score = newScore;
                        progress[g.Student].AddGrade(g); // Перезапишет
                        Console.WriteLine($"Оценка изменена на {newScore}.");
                    }
                    else
                    {
                        Console.WriteLine("Неверное значение оценки.");
                    }
                    return;
                }
            }
            Console.WriteLine("Оценка не найдена. Используйте пункт меню для добавления новой оценки.");
        }

        static void EditGradeInteractive()
        {
            Console.Write("Введите ФИО студента: ");
            string student = Console.ReadLine();
            Console.Write("Введите название предмета: ");
            string course = Console.ReadLine();
            Console.Write("Введите новую оценку (2,3,4,5): ");
            int newScore = int.Parse(Console.ReadLine());
            EditGrade(student, course, newScore);
        }

        static void ShowStudentAverage(string studentName)
        {
            if (!students.ContainsKey(studentName))
            {
                Console.WriteLine($"Студент {studentName} не найден.");
                return;
            }
            Student student = students[studentName];
            StudentProgress prog = progress[student];
            prog.ShowProgress();
        }

        static void ShowStudentAverageInteractive()
        {
            Console.Write("Введите ФИО студента: ");
            string name = Console.ReadLine();
            ShowStudentAverage(name);
        }

        static void ShowGroupAverage(string groupName)
        {
            if (!groups.ContainsKey(groupName))
            {
                Console.WriteLine($"Группа \"{groupName}\" не найдена.");
                return;
            }

            Group group = groups[groupName];
            if (group.Students.Count == 0)
            {
                Console.WriteLine($"В группе \"{groupName}\" нет студентов.");
                return;
            }

            double totalSum = 0;
            int studentCount = 0;
            Console.WriteLine($"\n=== Средний балл по группе \"{groupName}\" ===");
            
            foreach (Student student in group.Students)
            {
                StudentProgress prog = progress[student];
                double avg = prog.GetAverageScore();
                totalSum += avg;
                studentCount++;
                Console.WriteLine($"  {student.FullName}: {avg:F2}");
            }
            
            double groupAverage = totalSum / studentCount;
            Console.WriteLine($"\nОбщий средний балл группы: {groupAverage:F2}");
        }

        static void ShowGroupAverageInteractive()
        {
            Console.Write("Введите название группы: ");
            string name = Console.ReadLine();
            ShowGroupAverage(name);
        }

        static void ShowAllGroups()
        {
            if (groups.Count == 0)
            {
                Console.WriteLine("Нет созданных групп.");
                return;
            }
            Console.WriteLine("\n=== Список групп ===");
            foreach (var pair in groups)
            {
                Console.WriteLine($"{pair.Key} - {pair.Value.YearOfStudy} курс, {pair.Value.Students.Count} студентов");
            }
        }

        static void ShowAllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных студентов.");
                return;
            }
            Console.WriteLine("\n=== Список студентов ===");
            foreach (var pair in students)
            {
                Console.WriteLine($"{pair.Key} - группа: {pair.Value.Group.GroupName}");
            }
        }

        static void ShowAllCourses()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("Нет добавленных предметов.");
                return;
            }
            Console.WriteLine("\n=== Список предметов ===");
            foreach (var pair in courses)
            {
                Console.WriteLine(pair.Value.ToString());
            }
        }

        static void ShowGroupProgress(string groupName)
        {
            if (!groups.ContainsKey(groupName))
            {
                Console.WriteLine($"Группа \"{groupName}\" не найдена.");
                return;
            }

            Group group = groups[groupName];
            Console.WriteLine($"\n=== Успеваемость группы \"{groupName}\" ===");
            
            foreach (Student student in group.Students)
            {
                StudentProgress prog = progress[student];
                Console.WriteLine($"\n{student.FullName}:");
                if (prog.Grades.Count == 0)
                {
                    Console.WriteLine("  Нет оценок");
                }
                else
                {
                    foreach (Grade g in prog.Grades)
                    {
                        Console.WriteLine($"  {g.Course.CourseName}: {g.Score}");
                    }
                    Console.WriteLine($"  Средний балл: {prog.GetAverageScore():F2}");
                }
            }
        }

        static void ShowGroupProgressInteractive()
        {
            Console.Write("Введите название группы: ");
            string name = Console.ReadLine();
            ShowGroupProgress(name);
        }

        static void Main()
        {
            AddGroup("ИН-21", 2);
            AddGroup("ЭК-31", 3);
            
            AddCourse("Математика", 5);
            AddCourse("Программирование", 4);
            AddCourse("Базы данных", 4);
            AddCourse("Экономика", 3);
            
            AddStudent("Иванов Иван", "001", "ИН-21");
            AddStudent("Петрова Мария", "002", "ИН-21");
            AddStudent("Сидоров Алексей", "003", "ЭК-31");
            
            AddGrade("Иванов Иван", "Математика", 4, DateTime.Today.AddDays(-10));
            AddGrade("Иванов Иван", "Программирование", 5, DateTime.Today.AddDays(-5));
            AddGrade("Иванов Иван", "Базы данных", 4, DateTime.Today.AddDays(-3));
            AddGrade("Петрова Мария", "Математика", 5, DateTime.Today.AddDays(-10));
            AddGrade("Петрова Мария", "Программирование", 5, DateTime.Today.AddDays(-5));
            AddGrade("Петрова Мария", "Базы данных", 5, DateTime.Today.AddDays(-3));
            AddGrade("Сидоров Алексей", "Экономика", 3, DateTime.Today.AddDays(-7));
            AddGrade("Сидоров Алексей", "Математика", 3, DateTime.Today.AddDays(-2));

            int choice = -1;
            do
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine("║              УНИВЕРСИТЕТ                       ║");
                Console.WriteLine("╠════════════════════════════════════════════════╣");
                Console.WriteLine("║  1 - Добавить группу                           ║");
                Console.WriteLine("║  2 - Добавить студента                         ║");
                Console.WriteLine("║  3 - Добавить предмет                          ║");
                Console.WriteLine("║  4 - Добавить оценку (редактировать успеваемость)║");
                Console.WriteLine("║  5 - Изменить оценку                           ║");
                Console.WriteLine("║  6 - Средний балл студента                     ║");
                Console.WriteLine("║  7 - Средний балл по группе                    ║");
                Console.WriteLine("║  8 - Успеваемость группы                       ║");
                Console.WriteLine("║  9 - Показать все группы                       ║");
                Console.WriteLine("║ 10 - Показать всех студентов                   ║");
                Console.WriteLine("║ 11 - Показать все предметы                     ║");
                Console.WriteLine("║  0 - Выйти                                     ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.Write("Ваш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1: AddGroupInteractive(); break;
                    case 2: AddStudentInteractive(); break;
                    case 3: AddCourseInteractive(); break;
                    case 4: AddGradeInteractive(); break;
                    case 5: EditGradeInteractive(); break;
                    case 6: ShowStudentAverageInteractive(); break;
                    case 7: ShowGroupAverageInteractive(); break;
                    case 8: ShowGroupProgressInteractive(); break;
                    case 9: ShowAllGroups(); break;
                    case 10: ShowAllStudents(); break;
                    case 11: ShowAllCourses(); break;
                    case 0: Console.WriteLine("Выход из программы. До свидания!"); break;
                    default: Console.WriteLine("Неверный выбор. Попробуйте снова."); break;
                }
            } while (choice != 0);
        }
    }
}

