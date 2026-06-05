using System;
using System.Collections.Generic;

// 5.9. Автосервис
// Сущности: Автомобили (Cars), Мастера (Mechanics), Клиенты (Customers), Выполненные ремонты (Repairs)
// Функции: Добавление и связывание сущностей между собой,
//          подсчет числа заказов, обработанных каждым мастером

namespace AutoServiceApp
{
    class Customer
    {
        private string phoneNumber;     // Номер телефона (уникальный)
        private string fullName;        // ФИО
        private string address;         // Адрес
        private DateTime firstVisitDate; // Дата первого визита

        public Customer(string phoneNumber, string fullName, string address)
        {
            this.phoneNumber = phoneNumber;
            this.fullName = fullName;
            this.address = address;
            this.firstVisitDate = DateTime.Today;
        }

        public string PhoneNumber { get { return phoneNumber; } }
        public string FullName { get { return fullName; } }
        public string Address { get { return address; } }
        public DateTime FirstVisitDate { get { return firstVisitDate; } }

        public void ShowInfo()
        {
            Console.WriteLine($"  Клиент: {fullName}");
            Console.WriteLine($"  Телефон: {phoneNumber}");
            Console.WriteLine($"  Адрес: {address}");
            Console.WriteLine($"  Клиент с: {firstVisitDate:dd.MM.yyyy}");
        }
    }

    class Car
    {
        private string licensePlate;    // Госномер
        private string brand;           // Марка
        private string model;           // Модель
        private int year;               // Год выпуска
        private string vin;             // VIN номер
        private Customer owner;         // Владелец

        public Car(string licensePlate, string brand, string model, int year, string vin, Customer owner)
        {
            this.licensePlate = licensePlate;
            this.brand = brand;
            this.model = model;
            this.year = year;
            this.vin = vin;
            this.owner = owner;
        }

        public string LicensePlate { get { return licensePlate; } }
        public string Brand { get { return brand; } }
        public string Model { get { return model; } }
        public int Year { get { return year; } }
        public string Vin { get { return vin; } }
        public Customer Owner { get { return owner; } set { owner = value; } }

        public void ShowInfo()
        {
            Console.WriteLine($"  {brand} {model} ({year}), госномер: {licensePlate}");
            Console.WriteLine($"  VIN: {vin}");
            Console.WriteLine($"  Владелец: {owner.FullName}");
        }
    }

    class Mechanic
    {
        private string personnelNumber; // Табельный номер
        private string fullName;        // ФИО
        private string specialization;  // Специализация
        private int experience;         // Стаж работы (лет)
        private List<Repair> repairs;   // Выполненные ремонты

        public Mechanic(string personnelNumber, string fullName, string specialization, int experience)
        {
            this.personnelNumber = personnelNumber;
            this.fullName = fullName;
            this.specialization = specialization;
            this.experience = experience;
            this.repairs = new List<Repair>();
        }

        public string PersonnelNumber { get { return personnelNumber; } }
        public string FullName { get { return fullName; } }
        public string Specialization { get { return specialization; } }
        public int Experience { get { return experience; } }
        public List<Repair> Repairs { get { return repairs; } }

        public int GetRepairCount()
        {
            return repairs.Count;
        }

        public void AddRepair(Repair repair)
        {
            repairs.Add(repair);
        }

        public void ShowInfo()
        {
            Console.WriteLine($"  Мастер: {fullName}");
            Console.WriteLine($"  Специализация: {specialization}, стаж: {experience} лет");
            Console.WriteLine($"  Выполнено заказов: {repairs.Count}");
        }

        public void ShowRepairs()
        {
            if (repairs.Count == 0)
            {
                Console.WriteLine($"  У мастера {fullName} нет выполненных заказов.");
                return;
            }
            Console.WriteLine($"\n  Заказы мастера {fullName}:");
            foreach (Repair r in repairs)
            {
                Console.WriteLine($"    - {r.Date:dd.MM.yyyy}: {r.Car.Brand} {r.Car.Model}, {r.Description}, стоимость: {r.Cost:C}");
            }
        }
    }

    class Repair
    {
        private static int nextId = 1000;
        
        private int repairId;           // Уникальный номер заказа
        private Car car;                // Автомобиль
        private Mechanic mechanic;      // Мастер
        private DateTime date;          // Дата выполнения
        private string description;     // Описание работ
        private decimal cost;           // Стоимость
        private bool isWarranty;        // Гарантийный ли ремонт

        public Repair(Car car, Mechanic mechanic, DateTime date, string description, decimal cost, bool isWarranty)
        {
            this.repairId = nextId++;
            this.car = car;
            this.mechanic = mechanic;
            this.date = date;
            this.description = description;
            this.cost = cost;
            this.isWarranty = isWarranty;
        }

        public int RepairId { get { return repairId; } }
        public Car Car { get { return car; } }
        public Mechanic Mechanic { get { return mechanic; } }
        public DateTime Date { get { return date; } }
        public string Description { get { return description; } }
        public decimal Cost { get { return cost; } }
        public bool IsWarranty { get { return isWarranty; } }

        public void ShowInfo()
        {
            Console.WriteLine($"\n=== ЗАКАЗ №{repairId} ===");
            Console.WriteLine($"  Дата: {date:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"  Автомобиль: {car.Brand} {car.Model} ({car.LicensePlate})");
            Console.WriteLine($"  Мастер: {mechanic.FullName}");
            Console.WriteLine($"  Описание работ: {description}");
            Console.WriteLine($"  Стоимость: {cost:C}");
            Console.WriteLine($"  Тип: {(isWarranty ? "Гарантийный" : "Платный")}");
        }
    }

    class AutoService
    {
        static Dictionary<string, Customer> customers;      // Клиенты по телефону
        static Dictionary<string, Car> cars;                // Автомобили по госномеру
        static Dictionary<string, Mechanic> mechanics;      // Мастера по табельному номеру
        static List<Repair> repairs;                        // Все ремонты

        static AutoService()
        {
            customers = new Dictionary<string, Customer>();
            cars = new Dictionary<string, Car>();
            mechanics = new Dictionary<string, Mechanic>();
            repairs = new List<Repair>();
        }

        static void AddCustomer(string phoneNumber, string fullName, string address)
        {
            if (!customers.ContainsKey(phoneNumber))
            {
                Customer c = new Customer(phoneNumber, fullName, address);
                customers.Add(phoneNumber, c);
                Console.WriteLine($"Клиент {fullName} добавлен.");
            }
            else
            {
                Console.WriteLine($"Клиент с телефоном {phoneNumber} уже существует.");
            }
        }

        static void AddCustomerInteractive()
        {
            Console.Write("Введите номер телефона клиента: ");
            string phone = Console.ReadLine();
            Console.Write("Введите ФИО клиента: ");
            string name = Console.ReadLine();
            Console.Write("Введите адрес: ");
            string address = Console.ReadLine();
            AddCustomer(phone, name, address);
        }

        static void AddCar(string licensePlate, string brand, string model, int year, string vin, string ownerPhone)
        {
            if (!customers.ContainsKey(ownerPhone))
            {
                Console.WriteLine($"Клиент с телефоном {ownerPhone} не найден.");
                return;
            }
            if (cars.ContainsKey(licensePlate))
            {
                Console.WriteLine($"Автомобиль с госномером {licensePlate} уже существует.");
                return;
            }

            Customer owner = customers[ownerPhone];
            Car car = new Car(licensePlate, brand, model, year, vin, owner);
            cars.Add(licensePlate, car);
            Console.WriteLine($"Автомобиль {brand} {model} (госномер {licensePlate}) добавлен.");
        }

        static void AddCarInteractive()
        {
            Console.Write("Введите государственный номер: ");
            string plate = Console.ReadLine();
            Console.Write("Введите марку автомобиля: ");
            string brand = Console.ReadLine();
            Console.Write("Введите модель: ");
            string model = Console.ReadLine();
            Console.Write("Введите год выпуска: ");
            int year = int.Parse(Console.ReadLine());
            Console.Write("Введите VIN номер: ");
            string vin = Console.ReadLine();
            Console.Write("Введите телефон владельца: ");
            string phone = Console.ReadLine();
            AddCar(plate, brand, model, year, vin, phone);
        }

        static void AddMechanic(string personnelNumber, string fullName, string specialization, int experience)
        {
            if (!mechanics.ContainsKey(personnelNumber))
            {
                Mechanic m = new Mechanic(personnelNumber, fullName, specialization, experience);
                mechanics.Add(personnelNumber, m);
                Console.WriteLine($"Мастер {fullName} добавлен.");
            }
            else
            {
                Console.WriteLine($"Мастер с табельным номером {personnelNumber} уже существует.");
            }
        }

        static void AddMechanicInteractive()
        {
            Console.Write("Введите табельный номер мастера: ");
            string number = Console.ReadLine();
            Console.Write("Введите ФИО мастера: ");
            string name = Console.ReadLine();
            Console.Write("Введите специализацию: ");
            string spec = Console.ReadLine();
            Console.Write("Введите стаж работы (лет): ");
            int experience = int.Parse(Console.ReadLine());
            AddMechanic(number, name, spec, experience);
        }

        static void CreateRepair(string licensePlate, string mechanicNumber, 
                                  string description, decimal cost, bool isWarranty)
        {
            if (!cars.ContainsKey(licensePlate))
            {
                Console.WriteLine($"Автомобиль с госномером {licensePlate} не найден.");
                return;
            }
            if (!mechanics.ContainsKey(mechanicNumber))
            {
                Console.WriteLine($"Мастер с табельным номером {mechanicNumber} не найден.");
                return;
            }

            Car car = cars[licensePlate];
            Mechanic mechanic = mechanics[mechanicNumber];
            Repair repair = new Repair(car, mechanic, DateTime.Now, description, cost, isWarranty);
            repairs.Add(repair);
            mechanic.AddRepair(repair);
            
            Console.WriteLine($"\nЗаказ №{repair.RepairId} создан.");
            repair.ShowInfo();
        }

        static void CreateRepairInteractive()
        {
            Console.Write("Введите госномер автомобиля: ");
            string plate = Console.ReadLine();
            Console.Write("Введите табельный номер мастера: ");
            string mechanic = Console.ReadLine();
            Console.Write("Введите описание работ: ");
            string description = Console.ReadLine();
            Console.Write("Введите стоимость работ: ");
            decimal cost = decimal.Parse(Console.ReadLine());
            Console.Write("Ремонт гарантийный? (да/нет): ");
            bool isWarranty = Console.ReadLine().ToLower() == "да";
            CreateRepair(plate, mechanic, description, cost, isWarranty);
        }

        static void ShowMechanicStats()
        {
            if (mechanics.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных мастеров.");
                return;
            }

            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║     СТАТИСТИКА ПО МАСТЕРАМ                     ║");
            Console.WriteLine("╠════════════════════════════════════════════════╣");
            
            foreach (Mechanic m in mechanics.Values)
            {
                Console.WriteLine($"║  {m.FullName,-20} | Заказов: {m.GetRepairCount(),-4}     ║");
            }
            
            Console.WriteLine("╚════════════════════════════════════════════════╝");
            
            // Детализация по каждому мастеру
            foreach (Mechanic m in mechanics.Values)
            {
                m.ShowRepairs();
            }
        }

        static void ShowAllCustomers()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных клиентов.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ КЛИЕНТЫ ===");
            foreach (Customer c in customers.Values)
            {
                c.ShowInfo();
                Console.WriteLine();
            }
        }

        static void ShowAllCars()
        {
            if (cars.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных автомобилей.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ АВТОМОБИЛИ ===");
            foreach (Car c in cars.Values)
            {
                c.ShowInfo();
                Console.WriteLine();
            }
        }

        static void ShowAllMechanics()
        {
            if (mechanics.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных мастеров.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ МАСТЕРА ===");
            foreach (Mechanic m in mechanics.Values)
            {
                m.ShowInfo();
                Console.WriteLine();
            }
        }

        static void ShowAllRepairs()
        {
            if (repairs.Count == 0)
            {
                Console.WriteLine("Нет выполненных ремонтов.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ РЕМОНТЫ ===");
            foreach (Repair r in repairs)
            {
                r.ShowInfo();
            }
        }

        static void ShowCustomerCars(string phoneNumber)
        {
            if (!customers.ContainsKey(phoneNumber))
            {
                Console.WriteLine($"Клиент с телефоном {phoneNumber} не найден.");
                return;
            }

            Customer customer = customers[phoneNumber];
            Console.WriteLine($"\n=== АВТОМОБИЛИ КЛИЕНТА {customer.FullName} ===");
            
            bool found = false;
            foreach (Car c in cars.Values)
            {
                if (c.Owner.PhoneNumber == phoneNumber)
                {
                    found = true;
                    c.ShowInfo();
                }
            }
            
            if (!found)
            {
                Console.WriteLine("  У клиента нет зарегистрированных автомобилей.");
            }
        }

        static void ShowCustomerCarsInteractive()
        {
            Console.Write("Введите номер телефона клиента: ");
            string phone = Console.ReadLine();
            ShowCustomerCars(phone);
        }

        static void ShowCarRepairs(string licensePlate)
        {
            if (!cars.ContainsKey(licensePlate))
            {
                Console.WriteLine($"Автомобиль с госномером {licensePlate} не найден.");
                return;
            }

            Car car = cars[licensePlate];
            Console.WriteLine($"\n=== ИСТОРИЯ РЕМОНТОВ АВТОМОБИЛЯ {car.Brand} {car.Model} ({licensePlate}) ===");
            
            bool found = false;
            foreach (Repair r in repairs)
            {
                if (r.Car.LicensePlate == licensePlate)
                {
                    found = true;
                    Console.WriteLine($"  {r.Date:dd.MM.yyyy}: {r.Description} - {r.Cost:C} (мастер: {r.Mechanic.FullName})");
                }
            }
            
            if (!found)
            {
                Console.WriteLine("  Ремонтов не было.");
            }
        }

        static void ShowCarRepairsInteractive()
        {
            Console.Write("Введите госномер автомобиля: ");
            string plate = Console.ReadLine();
            ShowCarRepairs(plate);
        }

        static void ShowRevenue()
        {
            if (repairs.Count == 0)
            {
                Console.WriteLine("Нет выполненных ремонтов. Выручка: 0 руб.");
                return;
            }

            decimal totalRevenue = 0;
            decimal warrantyRevenue = 0;
            decimal paidRevenue = 0;
            
            foreach (Repair r in repairs)
            {
                totalRevenue += r.Cost;
                if (r.IsWarranty)
                    warrantyRevenue += r.Cost;
                else
                    paidRevenue += r.Cost;
            }
            
            Console.WriteLine("\n=== ВЫРУЧКА АВТОСЕРВИСА ===");
            Console.WriteLine($"  Всего выполнено заказов: {repairs.Count}");
            Console.WriteLine($"  Общая выручка: {totalRevenue:C}");
            Console.WriteLine($"    - Платные ремонты: {paidRevenue:C}");
            Console.WriteLine($"    - Гарантийные ремонты: {warrantyRevenue:C}");
            Console.WriteLine($"  Средняя стоимость заказа: {totalRevenue / repairs.Count:C}");
        }

        static void ShowRepairInfo(int repairId)
        {
            foreach (Repair r in repairs)
            {
                if (r.RepairId == repairId)
                {
                    r.ShowInfo();
                    return;
                }
            }
            Console.WriteLine($"Заказ №{repairId} не найден.");
        }

        static void ShowRepairInfoInteractive()
        {
            Console.Write("Введите номер заказа: ");
            int id = int.Parse(Console.ReadLine());
            ShowRepairInfo(id);
        }

        static void Main()
        {
            AddCustomer("+7-916-123-45-67", "Иванов Иван Петрович", "ул. Ленина, д. 10, кв. 5");
            AddCustomer("+7-915-987-65-43", "Петрова Мария Сергеевна", "ул. Гагарина, д. 25, кв. 12");
            AddCustomer("+7-903-555-12-34", "Сидоров Алексей Владимирович", "пр. Мира, д. 8, кв. 3");
            
            AddCar("А777АА77", "Toyota", "Camry", 2020, "JTDBE30K000000001", "+7-916-123-45-67");
            AddCar("В222ВВ77", "Hyundai", "Solaris", 2018, "KMHBT51JB00000002", "+7-915-987-65-43");
            AddCar("С333СС77", "KIA", "Rio", 2021, "KNPCN2BN000000003", "+7-916-123-45-67");
            AddCar("М444ММ77", "Lada", "Vesta", 2019, "XTA21900000000004", "+7-903-555-12-34");
            
            AddMechanic("M001", "Кузнецов Дмитрий Николаевич", "Двигатель", 8);
            AddMechanic("M002", "Смирнова Анна Викторовна", "Электрика", 5);
            AddMechanic("M003", "Васильев Олег Петрович", "Кузовные работы", 12);

            CreateRepair("А777АА77", "M001", "Замена масла и фильтров", 3500m, false);
            CreateRepair("А777АА77", "M001", "Диагностика двигателя", 2000m, true);
            CreateRepair("В222ВВ77", "M002", "Замена аккумулятора", 4500m, false);
            CreateRepair("С333СС77", "M003", "Полировка кузова", 8000m, false);
            CreateRepair("М444ММ77", "M001", "Ремонт головки блока цилиндров", 15000m, false);
            CreateRepair("В222ВВ77", "M002", "Ремонт генератора", 5200m, false);

            int choice = -1;
            do
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine("║              АВТОСЕРВИС                        ║");
                Console.WriteLine("╠════════════════════════════════════════════════╣");
                Console.WriteLine("║  1 - Добавить клиента                          ║");
                Console.WriteLine("║  2 - Добавить автомобиль                       ║");
                Console.WriteLine("║  3 - Добавить мастера                          ║");
                Console.WriteLine("║  4 - Выполнить ремонт (создать заказ)          ║");
                Console.WriteLine("║  5 - Подсчет заказов по мастерам               ║");
                Console.WriteLine("║  6 - Показать всех клиентов                    ║");
                Console.WriteLine("║  7 - Показать все автомобили                   ║");
                Console.WriteLine("║  8 - Показать всех мастеров                    ║");
                Console.WriteLine("║  9 - Показать все ремонты                      ║");
                Console.WriteLine("║ 10 - Показать автомобили клиента               ║");
                Console.WriteLine("║ 11 - Показать ремонты автомобиля               ║");
                Console.WriteLine("║ 12 - Показать выручку                          ║");
                Console.WriteLine("║ 13 - Информация о заказе                       ║");
                Console.WriteLine("║  0 - Выйти                                     ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.Write("Ваш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1: AddCustomerInteractive(); break;
                    case 2: AddCarInteractive(); break;
                    case 3: AddMechanicInteractive(); break;
                    case 4: CreateRepairInteractive(); break;
                    case 5: ShowMechanicStats(); break;
                    case 6: ShowAllCustomers(); break;
                    case 7: ShowAllCars(); break;
                    case 8: ShowAllMechanics(); break;
                    case 9: ShowAllRepairs(); break;
                    case 10: ShowCustomerCarsInteractive(); break;
                    case 11: ShowCarRepairsInteractive(); break;
                    case 12: ShowRevenue(); break;
                    case 13: ShowRepairInfoInteractive(); break;
                    case 0: Console.WriteLine("Выход из программы. До свидания!"); break;
                    default: Console.WriteLine("Неверный выбор. Попробуйте снова."); break;
                }
            } while (choice != 0);
        }
    }
}