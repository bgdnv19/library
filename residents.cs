using System;
using System.Collections.Generic;

// 5.8. Жильцы
// Сущности: Люди (People), Квартиры (Flats), Жильцы по квартирам (Setting),
//          Коммунальные платежи (Bills)
// Функции: Добавление сущностей, распределение жильцов по квартирам,
//          начисление и оплата коммунальных платежей

namespace ResidentsApp
{
    class Person
    {
        private string passportNumber;  
        private string fullName;      
        private DateTime birthDate;    
        private string phone;         
        private bool isOwner;           // Является ли собственником

        public Person(string passportNumber, string fullName, DateTime birthDate, string phone, bool isOwner)
        {
            this.passportNumber = passportNumber;
            this.fullName = fullName;
            this.birthDate = birthDate;
            this.phone = phone;
            this.isOwner = isOwner;
        }

        public string PassportNumber { get { return passportNumber; } }
        public string FullName { get { return fullName; } }
        public DateTime BirthDate { get { return birthDate; } }
        public string Phone { get { return phone; } }
        public bool IsOwner { get { return isOwner; } set { isOwner = value; } }

        public int GetAge()
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"  {fullName}, {GetAge()} лет");
            Console.WriteLine($"    Паспорт: {passportNumber}");
            Console.WriteLine($"    Телефон: {phone}");
            Console.WriteLine($"    Статус: {(isOwner ? "Собственник" : "Наниматель")}");
        }
    }

    class Flat
    {
        private int flatNumber;   
        private int entrance;      
        private int floor;           
        private int totalRooms;         
        private double totalArea;     
        private List<Person> residents; 

        public Flat(int flatNumber, int entrance, int floor, int totalRooms, double totalArea)
        {
            this.flatNumber = flatNumber;
            this.entrance = entrance;
            this.floor = floor;
            this.totalRooms = totalRooms;
            this.totalArea = totalArea;
            this.residents = new List<Person>();
        }

        public int FlatNumber { get { return flatNumber; } }
        public int Entrance { get { return entrance; } }
        public int Floor { get { return floor; } }
        public int TotalRooms { get { return totalRooms; } }
        public double TotalArea { get { return totalArea; } }
        public List<Person> Residents { get { return residents; } }

        public void AddResident(Person person)
        {
            if (!residents.Contains(person))
                residents.Add(person);
        }

        public bool RemoveResident(string passportNumber)
        {
            Person toRemove = residents.Find(p => p.PassportNumber == passportNumber);
            if (toRemove != null)
            {
                residents.Remove(toRemove);
                return true;
            }
            return false;
        }

        public Person GetOwner()
        {
            foreach (Person p in residents)
            {
                if (p.IsOwner)
                    return p;
            }
            return null;
        }

        public int GetResidentCount()
        {
            return residents.Count;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"\n=== Квартира №{flatNumber} ===");
            Console.WriteLine($"  Подъезд: {entrance}, Этаж: {floor}");
            Console.WriteLine($"  Комнат: {totalRooms}, Площадь: {totalArea} кв.м");
            Console.WriteLine($"  Количество жильцов: {residents.Count}");
            
            if (residents.Count > 0)
            {
                Console.WriteLine("  Жильцы:");
                foreach (Person p in residents)
                {
                    Console.WriteLine($"    - {p.FullName}{(p.IsOwner ? " (собственник)" : "")}");
                }
            }
            else
            {
                Console.WriteLine("  Жильцов нет");
            }
        }
    }

    class Bill
    {
        private Flat flat;
        private int month;
        private int year;
        private decimal heating;        // Отопление
        private decimal electricity;    // Электроэнергия
        private decimal water;          // Водоснабжение
        private decimal gas;            // Газ
        private decimal maintenance;    // Техобслуживание
        private decimal paid;           // Оплаченная сумма
        private bool isPaid;            // Статус оплаты

        public Bill(Flat flat, int month, int year)
        {
            this.flat = flat;
            this.month = month;
            this.year = year;
            this.heating = 0;
            this.electricity = 0;
            this.water = 0;
            this.gas = 0;
            this.maintenance = 0;
            this.paid = 0;
            this.isPaid = false;
        }

        public Flat Flat { get { return flat; } }
        public int Month { get { return month; } }
        public int Year { get { return year; } }
        public decimal Heating { get { return heating; } set { heating = value; } }
        public decimal Electricity { get { return electricity; } set { electricity = value; } }
        public decimal Water { get { return water; } set { water = value; } }
        public decimal Gas { get { return gas; } set { gas = value; } }
        public decimal Maintenance { get { return maintenance; } set { maintenance = value; } }
        public decimal Paid { get { return paid; } }
        public bool IsPaid { get { return isPaid; } }

        public decimal GetTotal()
        {
            return heating + electricity + water + gas + maintenance;
        }

        public decimal GetDebt()
        {
            return GetTotal() - paid;
        }

        public void MakePayment(decimal amount)
        {
            paid += amount;
            if (paid >= GetTotal())
            {
                isPaid = true;
                paid = GetTotal();
                Console.WriteLine($"  Квитанция за {GetMonthName()} {year} полностью оплачена.");
            }
            else
            {
                Console.WriteLine($"  Внесено {amount:C}. Остаток долга: {GetDebt():C}");
            }
        }

        private string GetMonthName()
        {
            string[] months = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
                                "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
            if (month >= 1 && month <= 12)
                return months[month - 1];
            return "Неизвестно";
        }

        public void ShowInfo()
        {
            Console.WriteLine($"\n=== КВИТАНЦИЯ ЗА {GetMonthName()} {year} ===");
            Console.WriteLine($"  Квартира №{flat.FlatNumber}");
            Console.WriteLine($"  Отопление: {heating:C}");
            Console.WriteLine($"  Электроэнергия: {electricity:C}");
            Console.WriteLine($"  Водоснабжение: {water:C}");
            Console.WriteLine($"  Газ: {gas:C}");
            Console.WriteLine($"  Техобслуживание: {maintenance:C}");
            Console.WriteLine($"  ИТОГО: {GetTotal():C}");
            Console.WriteLine($"  Оплачено: {paid:C}");
            if (isPaid)
                Console.WriteLine($"  Статус: ОПЛАЧЕНО");
            else
                Console.WriteLine($"  Статус: НЕ ОПЛАЧЕНО, долг: {GetDebt():C}");
        }
    }

    class ResidentSystem
    {
        static Dictionary<string, Person> persons;          // Люди по паспорту
        static Dictionary<int, Flat> flats;                 // Квартиры по номеру
        static Dictionary<string, List<Bill>> billsByFlat;  // Платежи по квартирам
        static List<Bill> allBills;                         // Все платежи

        static ResidentSystem()
        {
            persons = new Dictionary<string, Person>();
            flats = new Dictionary<int, Flat>();
            billsByFlat = new Dictionary<string, List<Bill>>();
            allBills = new List<Bill>();
        }

        static void AddPerson(string passportNumber, string fullName, DateTime birthDate, string phone, bool isOwner)
        {
            if (!persons.ContainsKey(passportNumber))
            {
                Person p = new Person(passportNumber, fullName, birthDate, phone, isOwner);
                persons.Add(passportNumber, p);
                Console.WriteLine($"Человек {fullName} добавлен.");
            }
            else
            {
                Console.WriteLine($"Человек с паспортом {passportNumber} уже существует.");
            }
        }

        static void AddPersonInteractive()
        {
            Console.Write("Введите номер паспорта: ");
            string passport = Console.ReadLine();
            Console.Write("Введите ФИО: ");
            string name = Console.ReadLine();
            Console.Write("Введите дату рождения (ГГГГ-ММ-ДД): ");
            DateTime birth = DateTime.Parse(Console.ReadLine());
            Console.Write("Введите телефон: ");
            string phone = Console.ReadLine();
            Console.Write("Является собственником? (да/нет): ");
            bool isOwner = Console.ReadLine().ToLower() == "да";
            AddPerson(passport, name, birth, phone, isOwner);
        }

        static void AddFlat(int flatNumber, int entrance, int floor, int totalRooms, double totalArea)
        {
            if (!flats.ContainsKey(flatNumber))
            {
                Flat f = new Flat(flatNumber, entrance, floor, totalRooms, totalArea);
                flats.Add(flatNumber, f);
                billsByFlat.Add(flatNumber.ToString(), new List<Bill>());
                Console.WriteLine($"Квартира №{flatNumber} добавлена.");
            }
            else
            {
                Console.WriteLine($"Квартира №{flatNumber} уже существует.");
            }
        }

        static void AddFlatInteractive()
        {
            Console.Write("Введите номер квартиры: ");
            int number = int.Parse(Console.ReadLine());
            Console.Write("Введите номер подъезда: ");
            int entrance = int.Parse(Console.ReadLine());
            Console.Write("Введите этаж: ");
            int floor = int.Parse(Console.ReadLine());
            Console.Write("Введите количество комнат: ");
            int rooms = int.Parse(Console.ReadLine());
            Console.Write("Введите общую площадь (кв.м): ");
            double area = double.Parse(Console.ReadLine());
            AddFlat(number, entrance, floor, rooms, area);
        }

        static void AddResidentToFlat(string passportNumber, int flatNumber)
        {
            if (!persons.ContainsKey(passportNumber))
            {
                Console.WriteLine($"Человек с паспортом {passportNumber} не найден.");
                return;
            }
            if (!flats.ContainsKey(flatNumber))
            {
                Console.WriteLine($"Квартира №{flatNumber} не найдена.");
                return;
            }

            Person person = persons[passportNumber];
            Flat flat = flats[flatNumber];

            foreach (Flat f in flats.Values)
            {
                if (f.Residents.Contains(person))
                {
                    Console.WriteLine($"{person.FullName} уже заселен в квартиру №{f.FlatNumber}.");
                    return;
                }
            }
            
            flat.AddResident(person);
            Console.WriteLine($"{person.FullName} заселен в квартиру №{flatNumber}.");
        }

        static void AddResidentToFlatInteractive()
        {
            Console.Write("Введите номер паспорта жильца: ");
            string passport = Console.ReadLine();
            Console.Write("Введите номер квартиры: ");
            int flat = int.Parse(Console.ReadLine());
            AddResidentToFlat(passport, flat);
        }

        static void RemoveResidentFromFlat(string passportNumber, int flatNumber)
        {
            if (!flats.ContainsKey(flatNumber))
            {
                Console.WriteLine($"Квартира №{flatNumber} не найдена.");
                return;
            }

            Flat flat = flats[flatNumber];
            if (flat.RemoveResident(passportNumber))
            {
                Console.WriteLine($"Жилец с паспортом {passportNumber} выселен из квартиры №{flatNumber}.");
            }
            else
            {
                Console.WriteLine($"Жилец с паспортом {passportNumber} не найден в квартире №{flatNumber}.");
            }
        }

        static void RemoveResidentFromFlatInteractive()
        {
            Console.Write("Введите номер паспорта жильца: ");
            string passport = Console.ReadLine();
            Console.Write("Введите номер квартиры: ");
            int flat = int.Parse(Console.ReadLine());
            RemoveResidentFromFlat(passport, flat);
        }

        static void CreateBill(int flatNumber, int month, int year, 
                               decimal heating, decimal electricity, 
                               decimal water, decimal gas, decimal maintenance)
        {
            if (!flats.ContainsKey(flatNumber))
            {
                Console.WriteLine($"Квартира №{flatNumber} не найдена.");
                return;
            }

            string key = flatNumber.ToString();
            foreach (Bill b in allBills)
            {
                if (b.Flat.FlatNumber == flatNumber && b.Month == month && b.Year == year)
                {
                    Console.WriteLine($"Квитанция за {month}.{year} для квартиры №{flatNumber} уже существует.");
                    return;
                }
            }

            Flat flat = flats[flatNumber];
            Bill bill = new Bill(flat, month, year);
            bill.Heating = heating;
            bill.Electricity = electricity;
            bill.Water = water;
            bill.Gas = gas;
            bill.Maintenance = maintenance;
            
            allBills.Add(bill);
            billsByFlat[flatNumber.ToString()].Add(bill);
            Console.WriteLine($"Квитанция за {GetMonthName(month)} {year} для квартиры №{flatNumber} создана. Сумма: {bill.GetTotal():C}");
        }

        static string GetMonthName(int month)
        {
            string[] months = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
                                "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
            if (month >= 1 && month <= 12)
                return months[month - 1];
            return "Неизвестно";
        }

        static void CreateBillInteractive()
        {
            Console.Write("Введите номер квартиры: ");
            int flat = int.Parse(Console.ReadLine());
            Console.Write("Введите месяц (1-12): ");
            int month = int.Parse(Console.ReadLine());
            Console.Write("Введите год: ");
            int year = int.Parse(Console.ReadLine());
            Console.Write("Введите сумму за отопление: ");
            decimal heating = decimal.Parse(Console.ReadLine());
            Console.Write("Введите сумму за электроэнергию: ");
            decimal electricity = decimal.Parse(Console.ReadLine());
            Console.Write("Введите сумму за водоснабжение: ");
            decimal water = decimal.Parse(Console.ReadLine());
            Console.Write("Введите сумму за газ: ");
            decimal gas = decimal.Parse(Console.ReadLine());
            Console.Write("Введите сумму за техобслуживание: ");
            decimal maintenance = decimal.Parse(Console.ReadLine());
            
            CreateBill(flat, month, year, heating, electricity, water, gas, maintenance);
        }

        static void PayBill(int flatNumber, int month, int year, decimal amount)
        {
            if (!flats.ContainsKey(flatNumber))
            {
                Console.WriteLine($"Квартира №{flatNumber} не найдена.");
                return;
            }

            Bill targetBill = null;
            foreach (Bill b in allBills)
            {
                if (b.Flat.FlatNumber == flatNumber && b.Month == month && b.Year == year)
                {
                    targetBill = b;
                    break;
                }
            }

            if (targetBill == null)
            {
                Console.WriteLine($"Квитанция за {month}.{year} для квартиры №{flatNumber} не найдена.");
                return;
            }

            if (targetBill.IsPaid)
            {
                Console.WriteLine($"Квитанция уже полностью оплачена.");
                return;
            }

            targetBill.MakePayment(amount);
        }

        static void PayBillInteractive()
        {
            Console.Write("Введите номер квартиры: ");
            int flat = int.Parse(Console.ReadLine());
            Console.Write("Введите месяц (1-12): ");
            int month = int.Parse(Console.ReadLine());
            Console.Write("Введите год: ");
            int year = int.Parse(Console.ReadLine());
            Console.Write("Введите сумму оплаты: ");
            decimal amount = decimal.Parse(Console.ReadLine());
            PayBill(flat, month, year, amount);
        }

        static void ShowAllFlats()
        {
            if (flats.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных квартир.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ КВАРТИРЫ ===");
            foreach (Flat f in flats.Values)
            {
                f.ShowInfo();
            }
        }

        static void ShowAllPeople()
        {
            if (persons.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных людей.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ ЖИЛЬЦЫ ===");
            foreach (Person p in persons.Values)
            {
                p.ShowInfo();
            }
        }

        static void ShowFlatResidents(int flatNumber)
        {
            if (!flats.ContainsKey(flatNumber))
            {
                Console.WriteLine($"Квартира №{flatNumber} не найдена.");
                return;
            }
            flats[flatNumber].ShowInfo();
        }

        static void ShowFlatResidentsInteractive()
        {
            Console.Write("Введите номер квартиры: ");
            int flat = int.Parse(Console.ReadLine());
            ShowFlatResidents(flat);
        }

        static void ShowFlatBills(int flatNumber)
        {
            if (!flats.ContainsKey(flatNumber))
            {
                Console.WriteLine($"Квартира №{flatNumber} не найдена.");
                return;
            }

            List<Bill> bills = billsByFlat[flatNumber.ToString()];
            if (bills.Count == 0)
            {
                Console.WriteLine($"Для квартиры №{flatNumber} нет квитанций.");
                return;
            }

            Console.WriteLine($"\n=== ПЛАТЕЖИ КВАРТИРЫ №{flatNumber} ===");
            decimal totalPaid = 0;
            decimal totalBilled = 0;
            decimal totalDebt = 0;

            foreach (Bill b in bills)
            {
                b.ShowInfo();
                totalBilled += b.GetTotal();
                totalPaid += b.Paid;
                totalDebt += b.GetDebt();
                Console.WriteLine();
            }

            Console.WriteLine($"ИТОГО НАЧИСЛЕНО: {totalBilled:C}");
            Console.WriteLine($"ИТОГО ОПЛАЧЕНО: {totalPaid:C}");
            Console.WriteLine($"ИТОГО ДОЛГ: {totalDebt:C}");
        }

        static void ShowFlatBillsInteractive()
        {
            Console.Write("Введите номер квартиры: ");
            int flat = int.Parse(Console.ReadLine());
            ShowFlatBills(flat);
        }

        static void ShowAllDebts()
        {
            Console.WriteLine("\n=== ЗАДОЛЖЕННОСТИ ПО КОММУНАЛЬНЫМ ПЛАТЕЖАМ ===");
            bool hasDebts = false;
            
            foreach (Bill b in allBills)
            {
                if (!b.IsPaid)
                {
                    hasDebts = true;
                    Console.WriteLine($"  Кв.№{b.Flat.FlatNumber} - {GetMonthName(b.Month)} {b.Year}: долг {b.GetDebt():C}");
                }
            }
            
            if (!hasDebts)
            {
                Console.WriteLine("  Нет задолженностей. Все платежи оплачены.");
            }
        }

        static void ShowBuildingStatistics()
        {
            Console.WriteLine("\n=== СТАТИСТИКА ПО ДОМУ ===");
            Console.WriteLine($"  Всего квартир: {flats.Count}");
            
            int totalResidents = 0;
            int totalOwners = 0;
            foreach (Flat f in flats.Values)
            {
                totalResidents += f.GetResidentCount();
                if (f.GetOwner() != null)
                    totalOwners++;
            }
            
            Console.WriteLine($"  Всего жильцов: {totalResidents}");
            Console.WriteLine($"  Квартир с собственниками: {totalOwners}");
            Console.WriteLine($"  Квартир без жильцов: {flats.Count - totalResidents}");
            
            decimal totalBilled = 0;
            decimal totalPaid = 0;
            foreach (Bill b in allBills)
            {
                totalBilled += b.GetTotal();
                totalPaid += b.Paid;
            }
            
            Console.WriteLine($"  Всего начислено: {totalBilled:C}");
            Console.WriteLine($"  Всего оплачено: {totalPaid:C}");
            Console.WriteLine($"  Общий долг: {totalBilled - totalPaid:C}");
        }

        static void Main()
        {
            AddPerson("4512 345678", "Иванов Иван Петрович", new DateTime(1980, 5, 15), "+7-916-123-45-67", true);
            AddPerson("4512 876543", "Иванова Мария Сергеевна", new DateTime(1985, 3, 22), "+7-915-987-65-43", false);
            AddPerson("4512 111222", "Петров Сидор Васильевич", new DateTime(1975, 11, 8), "+7-903-555-12-34", true);
            AddPerson("4512 333444", "Смирнова Анна Викторовна", new DateTime(1990, 7, 30), "+7-916-777-88-99", false);
            AddPerson("4512 555666", "Кузнецов Дмитрий Николаевич", new DateTime(2000, 1, 20), "+7-925-444-55-66", false);
            
            AddFlat(1, 1, 1, 2, 45.5);
            AddFlat(2, 1, 1, 1, 28.3);
            AddFlat(3, 1, 2, 3, 68.7);
            AddFlat(4, 2, 1, 2, 42.0);
            AddFlat(5, 2, 2, 1, 30.5);
            
            AddResidentToFlat("4512 345678", 1);
            AddResidentToFlat("4512 876543", 1);
            AddResidentToFlat("4512 111222", 2);
            AddResidentToFlat("4512 333444", 3);
            AddResidentToFlat("4512 555666", 3);

            CreateBill(1, 5, 2026, 1200m, 850m, 600m, 300m, 1100m);
            CreateBill(2, 5, 2026, 800m, 450m, 400m, 200m, 750m);
            CreateBill(3, 5, 2026, 1800m, 1200m, 900m, 450m, 1600m);
            CreateBill(1, 6, 2026, 1200m, 920m, 650m, 320m, 1100m);
            CreateBill(2, 6, 2026, 800m, 480m, 420m, 210m, 750m);

            PayBill(1, 5, 2026, 4050m);
            PayBill(2, 5, 2026, 2600m);

            int choice = -1;
            do
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine("║                ЖИЛЬЦЫ                          ║");
                Console.WriteLine("╠════════════════════════════════════════════════╣");
                Console.WriteLine("║  1 - Добавить жильца                          ║");
                Console.WriteLine("║  2 - Добавить квартиру                        ║");
                Console.WriteLine("║  3 - Заселить жильца в квартиру               ║");
                Console.WriteLine("║  4 - Выселить жильца                          ║");
                Console.WriteLine("║  5 - Создать квитанцию на оплату              ║");
                Console.WriteLine("║  6 - Оплатить коммунальные услуги             ║");
                Console.WriteLine("║  7 - Показать все квартиры                    ║");
                Console.WriteLine("║  8 - Показать всех жильцов                    ║");
                Console.WriteLine("║  9 - Показать жильцов квартиры                ║");
                Console.WriteLine("║ 10 - Показать платежи по квартире             ║");
                Console.WriteLine("║ 11 - Показать все задолженности               ║");
                Console.WriteLine("║ 12 - Показать статистику по дому              ║");
                Console.WriteLine("║  0 - Выйти                                    ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.Write("Ваш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1: AddPersonInteractive(); break;
                    case 2: AddFlatInteractive(); break;
                    case 3: AddResidentToFlatInteractive(); break;
                    case 4: RemoveResidentFromFlatInteractive(); break;
                    case 5: CreateBillInteractive(); break;
                    case 6: PayBillInteractive(); break;
                    case 7: ShowAllFlats(); break;
                    case 8: ShowAllPeople(); break;
                    case 9: ShowFlatResidentsInteractive(); break;
                    case 10: ShowFlatBillsInteractive(); break;
                    case 11: ShowAllDebts(); break;
                    case 12: ShowBuildingStatistics(); break;
                    case 0: Console.WriteLine("Выход из программы. До свидания!"); break;
                    default: Console.WriteLine("Неверный выбор. Попробуйте снова."); break;
                }
            } while (choice != 0);
        }
    }
}