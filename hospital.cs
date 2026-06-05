using System;
using System.Collections.Generic;

// 5.6. Журнал учёта больных
// Сущности: Больные (Patients), Палаты (Rooms), 
//          Состояние больных (PatState), Врачи (Doctors)
// Функции: Добавление данных, вывод параметров состояния заданного больного,
//          подсчет количества больных в заданной палате и лечащихся у заданного врача

namespace HospitalApp
{
    enum Severity
    {
        Satisfactory,   // Удовлетворительное
        Moderate,       // Средней тяжести
        Severe,         // Тяжелое
        Critical        // Критическое
    }

    class Doctor
    {
        private string personnelNumber; // Табельный номер
        private string fullName;        // ФИО
        private string specialization;  // Специализация
        private string phone;           // Телефон

        public Doctor(string personnelNumber, string fullName, string specialization, string phone)
        {
            this.personnelNumber = personnelNumber;
            this.fullName = fullName;
            this.specialization = specialization;
            this.phone = phone;
        }

        public string PersonnelNumber { get { return personnelNumber; } }
        public string FullName { get { return fullName; } }
        public string Specialization { get { return specialization; } }
        public string Phone { get { return phone; } }

        public override string ToString()
        {
            return $"{fullName} ({specialization})";
        }
    }

    class Room
    {
        private int roomNumber;        
        private int maxCapacity;        // Максимальное количество мест
        private string department;      // Отделение

        public Room(int roomNumber, int maxCapacity, string department)
        {
            this.roomNumber = roomNumber;
            this.maxCapacity = maxCapacity;
            this.department = department;
        }

        public int RoomNumber { get { return roomNumber; } }
        public int MaxCapacity { get { return maxCapacity; } }
        public string Department { get { return department; } }

        public override string ToString()
        {
            return $"Палата №{roomNumber} ({department}), мест: {maxCapacity}";
        }
    }

    class Patient
    {
        private string medicalCardNumber;   // Номер медкарты
        private string fullName;            // ФИО
        private DateTime birthDate;         // Дата рождения
        private DateTime admissionDate;     // Дата поступления
        private Room room;                  // Палата
        private Doctor attendingDoctor;     // Лечащий врач

        public Patient(string medicalCardNumber, string fullName, DateTime birthDate, 
                       DateTime admissionDate, Room room, Doctor doctor)
        {
            this.medicalCardNumber = medicalCardNumber;
            this.fullName = fullName;
            this.birthDate = birthDate;
            this.admissionDate = admissionDate;
            this.room = room;
            this.attendingDoctor = doctor;
        }

        public string MedicalCardNumber { get { return medicalCardNumber; } }
        public string FullName { get { return fullName; } }
        public DateTime BirthDate { get { return birthDate; } }
        public DateTime AdmissionDate { get { return admissionDate; } }
        public Room Room { get { return room; } set { room = value; } }
        public Doctor AttendingDoctor { get { return attendingDoctor; } set { attendingDoctor = value; } }

        public int GetAge()
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"\n=== Больной: {fullName} ===");
            Console.WriteLine($"  Медкарта №: {medicalCardNumber}");
            Console.WriteLine($"  Возраст: {GetAge()} лет");
            Console.WriteLine($"  Дата поступления: {admissionDate:dd.MM.yyyy}");
            Console.WriteLine($"  Палата: {room.RoomNumber} ({room.Department})");
            Console.WriteLine($"  Лечащий врач: {attendingDoctor.FullName} ({attendingDoctor.Specialization})");
        }
    }

    class PatientState
    {
        private Patient patient;
        private DateTime recordDate;
        private Severity severity;
        private string diagnosis;           // Диагноз
        private string temperature;         // Температура
        private string bloodPressure;       // Давление
        private string notes;               // Заметки врача

        public PatientState(Patient patient, DateTime recordDate, Severity severity,
                            string diagnosis, string temperature, string bloodPressure, string notes)
        {
            this.patient = patient;
            this.recordDate = recordDate;
            this.severity = severity;
            this.diagnosis = diagnosis;
            this.temperature = temperature;
            this.bloodPressure = bloodPressure;
            this.notes = notes;
        }

        public Patient Patient { get { return patient; } }
        public DateTime RecordDate { get { return recordDate; } }
        public Severity Severity { get { return severity; } }
        public string Diagnosis { get { return diagnosis; } }
        public string Temperature { get { return temperature; } }
        public string BloodPressure { get { return bloodPressure; } }
        public string Notes { get { return notes; } }

        public string GetSeverityString()
        {
            switch (severity)
            {
                case Severity.Satisfactory: return "Удовлетворительное";
                case Severity.Moderate: return "Средней тяжести";
                case Severity.Severe: return "Тяжелое";
                case Severity.Critical: return "Критическое";
                default: return "Не определено";
            }
        }

        public void ShowInfo()
        {
            Console.WriteLine($"\n=== СОСТОЯНИЕ БОЛЬНОГО ===");
            Console.WriteLine($"  Пациент: {patient.FullName}");
            Console.WriteLine($"  Дата осмотра: {recordDate:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"  Степень тяжести: {GetSeverityString()}");
            Console.WriteLine($"  Диагноз: {diagnosis}");
            Console.WriteLine($"  Температура: {temperature}°C");
            Console.WriteLine($"  Давление: {bloodPressure} мм рт.ст.");
            if (!string.IsNullOrEmpty(notes))
                Console.WriteLine($"  Заметки: {notes}");
        }
    }

    class HospitalSystem
    {
        static Dictionary<string, Doctor> doctors;          // Врачи по табельному номеру
        static Dictionary<int, Room> rooms;                 // Палаты по номеру
        static Dictionary<string, Patient> patients;        // Больные по номеру медкарты
        static List<PatientState> patientStates;            // Журнал состояний больных

        static HospitalSystem()
        {
            doctors = new Dictionary<string, Doctor>();
            rooms = new Dictionary<int, Room>();
            patients = new Dictionary<string, Patient>();
            patientStates = new List<PatientState>();
        }

        static void AddDoctor(string personnelNumber, string fullName, string specialization, string phone)
        {
            if (!doctors.ContainsKey(personnelNumber))
            {
                Doctor d = new Doctor(personnelNumber, fullName, specialization, phone);
                doctors.Add(personnelNumber, d);
                Console.WriteLine($"Врач {fullName} добавлен.");
            }
            else
            {
                Console.WriteLine($"Врач с табельным номером {personnelNumber} уже существует.");
            }
        }

        static void AddDoctorInteractive()
        {
            Console.Write("Введите табельный номер врача: ");
            string number = Console.ReadLine();
            Console.Write("Введите ФИО врача: ");
            string name = Console.ReadLine();
            Console.Write("Введите специализацию: ");
            string spec = Console.ReadLine();
            Console.Write("Введите телефон: ");
            string phone = Console.ReadLine();
            AddDoctor(number, name, spec, phone);
        }

        static void AddRoom(int roomNumber, int maxCapacity, string department)
        {
            if (!rooms.ContainsKey(roomNumber))
            {
                Room r = new Room(roomNumber, maxCapacity, department);
                rooms.Add(roomNumber, r);
                Console.WriteLine($"Палата №{roomNumber} добавлена.");
            }
            else
            {
                Console.WriteLine($"Палата №{roomNumber} уже существует.");
            }
        }

        static void AddRoomInteractive()
        {
            Console.Write("Введите номер палаты: ");
            int number = int.Parse(Console.ReadLine());
            Console.Write("Введите максимальное количество мест: ");
            int capacity = int.Parse(Console.ReadLine());
            Console.Write("Введите название отделения: ");
            string department = Console.ReadLine();
            AddRoom(number, capacity, department);
        }

        static void AddPatient(string medicalCardNumber, string fullName, DateTime birthDate,
                               DateTime admissionDate, int roomNumber, string doctorNumber)
        {
            if (!rooms.ContainsKey(roomNumber))
            {
                Console.WriteLine($"Палата №{roomNumber} не найдена.");
                return;
            }
            if (!doctors.ContainsKey(doctorNumber))
            {
                Console.WriteLine($"Врач с табельным номером {doctorNumber} не найден.");
                return;
            }
            if (patients.ContainsKey(medicalCardNumber))
            {
                Console.WriteLine($"Пациент с медкартой №{medicalCardNumber} уже существует.");
                return;
            }

            Room room = rooms[roomNumber];
            Doctor doctor = doctors[doctorNumber];
            Patient p = new Patient(medicalCardNumber, fullName, birthDate, admissionDate, room, doctor);
            patients.Add(medicalCardNumber, p);
            Console.WriteLine($"Пациент {fullName} добавлен.");
        }

        static void AddPatientInteractive()
        {
            Console.Write("Введите номер медицинской карты: ");
            string card = Console.ReadLine();
            Console.Write("Введите ФИО пациента: ");
            string name = Console.ReadLine();
            Console.Write("Введите дату рождения (ГГГГ-ММ-ДД): ");
            DateTime birth = DateTime.Parse(Console.ReadLine());
            Console.Write("Введите дату поступления (ГГГГ-ММ-ДД): ");
            DateTime admission = DateTime.Parse(Console.ReadLine());
            Console.Write("Введите номер палаты: ");
            int room = int.Parse(Console.ReadLine());
            Console.Write("Введите табельный номер лечащего врача: ");
            string doctor = Console.ReadLine();
            AddPatient(card, name, birth, admission, room, doctor);
        }

        static void AddPatientState(string medicalCardNumber, Severity severity, 
                                     string diagnosis, string temperature, 
                                     string bloodPressure, string notes)
        {
            if (!patients.ContainsKey(medicalCardNumber))
            {
                Console.WriteLine($"Пациент с медкартой №{medicalCardNumber} не найден.");
                return;
            }

            Patient patient = patients[medicalCardNumber];
            PatientState state = new PatientState(patient, DateTime.Now, severity, 
                                                   diagnosis, temperature, bloodPressure, notes);
            patientStates.Add(state);
            Console.WriteLine($"Состояние пациента {patient.FullName} зафиксировано.");
        }

        static Severity InputSeverity()
        {
            Console.WriteLine("Выберите степень тяжести:");
            Console.WriteLine("1 - Удовлетворительное");
            Console.WriteLine("2 - Средней тяжести");
            Console.WriteLine("3 - Тяжелое");
            Console.WriteLine("4 - Критическое");
            Console.Write("Ваш выбор: ");
            int choice = int.Parse(Console.ReadLine());
            
            switch (choice)
            {
                case 1: return Severity.Satisfactory;
                case 2: return Severity.Moderate;
                case 3: return Severity.Severe;
                case 4: return Severity.Critical;
                default: return Severity.Satisfactory;
            }
        }

        static void AddPatientStateInteractive()
        {
            Console.Write("Введите номер медицинской карты пациента: ");
            string card = Console.ReadLine();
            Severity severity = InputSeverity();
            Console.Write("Введите диагноз: ");
            string diagnosis = Console.ReadLine();
            Console.Write("Введите температуру: ");
            string temp = Console.ReadLine();
            Console.Write("Введите давление (верхнее/нижнее): ");
            string pressure = Console.ReadLine();
            Console.Write("Введите заметки (необязательно): ");
            string notes = Console.ReadLine();
            AddPatientState(card, severity, diagnosis, temp, pressure, notes);
        }

        static void ShowPatientStates(string medicalCardNumber)
        {
            if (!patients.ContainsKey(medicalCardNumber))
            {
                Console.WriteLine($"Пациент с медкартой №{medicalCardNumber} не найден.");
                return;
            }

            Patient patient = patients[medicalCardNumber];
            Console.WriteLine($"\n=== ИСТОРИЯ СОСТОЯНИЙ ПАЦИЕНТА {patient.FullName} ===");
            
            bool found = false;
            foreach (PatientState state in patientStates)
            {
                if (state.Patient.MedicalCardNumber == medicalCardNumber)
                {
                    found = true;
                    state.ShowInfo();
                }
            }
            
            if (!found)
            {
                Console.WriteLine("Нет записей о состоянии пациента.");
            }
        }

        static void ShowPatientStatesInteractive()
        {
            Console.Write("Введите номер медицинской карты пациента: ");
            string card = Console.ReadLine();
            ShowPatientStates(card);
        }

        static void CountPatientsInRoom(int roomNumber)
        {
            if (!rooms.ContainsKey(roomNumber))
            {
                Console.WriteLine($"Палата №{roomNumber} не найдена.");
                return;
            }

            int count = 0;
            foreach (Patient p in patients.Values)
            {
                if (p.Room.RoomNumber == roomNumber)
                {
                    count++;
                }
            }
            
            Console.WriteLine($"\n=== ПАЛАТА №{roomNumber} ===");
            Console.WriteLine($"Количество больных в палате: {count}");
            
            if (count > 0)
            {
                Console.WriteLine("\nСписок больных:");
                foreach (Patient p in patients.Values)
                {
                    if (p.Room.RoomNumber == roomNumber)
                    {
                        Console.WriteLine($"  - {p.FullName} (медкарта №{p.MedicalCardNumber})");
                    }
                }
            }
        }

        static void CountPatientsInRoomInteractive()
        {
            Console.Write("Введите номер палаты: ");
            int number = int.Parse(Console.ReadLine());
            CountPatientsInRoom(number);
        }

        static void CountPatientsByDoctor(string doctorNumber)
        {
            if (!doctors.ContainsKey(doctorNumber))
            {
                Console.WriteLine($"Врач с табельным номером {doctorNumber} не найден.");
                return;
            }

            Doctor doctor = doctors[doctorNumber];
            int count = 0;
            foreach (Patient p in patients.Values)
            {
                if (p.AttendingDoctor.PersonnelNumber == doctorNumber)
                {
                    count++;
                }
            }
            
            Console.WriteLine($"\n=== ВРАЧ {doctor.FullName} ===");
            Console.WriteLine($"Количество пациентов у врача: {count}");
            
            if (count > 0)
            {
                Console.WriteLine("\nСписок пациентов:");
                foreach (Patient p in patients.Values)
                {
                    if (p.AttendingDoctor.PersonnelNumber == doctorNumber)
                    {
                        Console.WriteLine($"  - {p.FullName} (палата №{p.Room.RoomNumber})");
                    }
                }
            }
        }

        static void CountPatientsByDoctorInteractive()
        {
            Console.Write("Введите табельный номер врача: ");
            string number = Console.ReadLine();
            CountPatientsByDoctor(number);
        }

        // --- Показать всех врачей ---
        static void ShowAllDoctors()
        {
            if (doctors.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных врачей.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ ВРАЧИ ===");
            foreach (Doctor d in doctors.Values)
            {
                Console.WriteLine($"  {d.FullName} ({d.Specialization}), тел: {d.Phone}");
            }
        }

        static void ShowAllRooms()
        {
            if (rooms.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных палат.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ ПАЛАТЫ ===");
            foreach (Room r in rooms.Values)
            {
                Console.WriteLine($"  {r.ToString()}");
            }
        }

        static void ShowAllPatients()
        {
            if (patients.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных больных.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ БОЛЬНЫЕ ===");
            foreach (Patient p in patients.Values)
            {
                p.ShowInfo();
            }
        }

        static void ShowPatientInfo(string medicalCardNumber)
        {
            if (!patients.ContainsKey(medicalCardNumber))
            {
                Console.WriteLine($"Пациент с медкартой №{medicalCardNumber} не найден.");
                return;
            }
            patients[medicalCardNumber].ShowInfo();
        }

        static void ShowPatientInfoInteractive()
        {
            Console.Write("Введите номер медицинской карты: ");
            string card = Console.ReadLine();
            ShowPatientInfo(card);
        }

        static void Main()
        {
            AddDoctor("D001", "Иванов Иван Петрович", "Терапевт", "+7-916-123-45-67");
            AddDoctor("D002", "Петрова Мария Сергеевна", "Хирург", "+7-915-987-65-43");
            AddDoctor("D003", "Сидоров Алексей Владимирович", "Кардиолог", "+7-903-555-12-34");
            
            AddRoom(101, 4, "Терапевтическое");
            AddRoom(102, 2, "Кардиологическое");
            AddRoom(201, 3, "Хирургическое");
            AddRoom(202, 2, "Реанимация");
            
            AddPatient("MC001", "Кузнецов Петр Иванович", new DateTime(1955, 3, 15), 
                       DateTime.Today.AddDays(-10), 101, "D001");
            AddPatient("MC002", "Смирнова Анна Викторовна", new DateTime(1972, 7, 22), 
                       DateTime.Today.AddDays(-5), 101, "D001");
            AddPatient("MC003", "Васильев Дмитрий Николаевич", new DateTime(1985, 11, 8), 
                       DateTime.Today.AddDays(-3), 201, "D002");
            AddPatient("MC004", "Морозова Елена Петровна", new DateTime(1968, 1, 30), 
                       DateTime.Today.AddDays(-7), 102, "D003");

            AddPatientState("MC001", Severity.Satisfactory, "Гипертония", "36.6", "130/80", "Чувствует себя удовлетворительно");
            AddPatientState("MC001", Severity.Moderate, "Гипертонический криз", "37.2", "160/95", "Назначено лечение");
            AddPatientState("MC002", Severity.Satisfactory, "ОРВИ", "37.5", "120/75", "Кашель, насморк");
            AddPatientState("MC003", Severity.Severe, "Аппендицит", "38.5", "130/85", "Готовится к операции");
            AddPatientState("MC004", Severity.Moderate, "Ишемическая болезнь", "36.8", "145/90", "Под наблюдением");

            int choice = -1;
            do
            {
                Console.WriteLine("\n╔═════════════════════════════════════════════╗");
                Console.WriteLine("║         ЖУРНАЛ УЧЁТА БОЛЬНЫХ                  ║");
                Console.WriteLine("╠═══════════════════════════════════════════════╣");
                Console.WriteLine("║  1 - Добавить врача                           ║");
                Console.WriteLine("║  2 - Добавить палату                          ║");
                Console.WriteLine("║  3 - Добавить больного                        ║");
                Console.WriteLine("║  4 - Добавить запись о состоянии              ║");
                Console.WriteLine("║  5 - Вывести параметры состояния больного     ║");
                Console.WriteLine("║  6 - Подсчитать больных в палате              ║");
                Console.WriteLine("║  7 - Подсчитать больных у врача               ║");
                Console.WriteLine("║  8 - Показать всех врачей                     ║");
                Console.WriteLine("║  9 - Показать все палаты                      ║");
                Console.WriteLine("║ 10 - Показать всех больных                    ║");
                Console.WriteLine("║ 11 - Информация о больном                     ║");
                Console.WriteLine("║  0 - Выйти                                    ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.Write("Ваш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1: AddDoctorInteractive(); break;
                    case 2: AddRoomInteractive(); break;
                    case 3: AddPatientInteractive(); break;
                    case 4: AddPatientStateInteractive(); break;
                    case 5: ShowPatientStatesInteractive(); break;
                    case 6: CountPatientsInRoomInteractive(); break;
                    case 7: CountPatientsByDoctorInteractive(); break;
                    case 8: ShowAllDoctors(); break;
                    case 9: ShowAllRooms(); break;
                    case 10: ShowAllPatients(); break;
                    case 11: ShowPatientInfoInteractive(); break;
                    case 0: Console.WriteLine("Выход из программы. До свидания!"); break;
                    default: Console.WriteLine("Неверный выбор. Попробуйте снова."); break;
                }
            } while (choice != 0);
        }
    }
}