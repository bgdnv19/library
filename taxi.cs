using System;
using System.Collections.Generic;

// 5.10. Такси
// Сущности: Автомобили (Cars), Водители (Drivers), Клиенты (Customers), Заказы (Orders)
// Функции: Добавление и редактирование сущностей,
//          подсчет количества заказов за заданный день

namespace TaxiApp
{
    class Car
    {
        private string licensePlate;    // Госномер
        private string brand;           // Марка
        private string model;           // Модель
        private int year;               // Год выпуска
        private string color;           // Цвет
        private string carClass;        // Класс (Эконом, Комфорт, Бизнес)

        public Car(string licensePlate, string brand, string model, int year, string color, string carClass)
        {
            this.licensePlate = licensePlate;
            this.brand = brand;
            this.model = model;
            this.year = year;
            this.color = color;
            this.carClass = carClass;
        }

        public string LicensePlate { get { return licensePlate; } }
        public string Brand { get { return brand; } }
        public string Model { get { return model; } }
        public int Year { get { return year; } }
        public string Color { get { return color; } }
        public string CarClass { get { return carClass; } }

        public void ShowInfo()
        {
            Console.WriteLine($"  {brand} {model} ({year}), {color}, госномер: {licensePlate}");
            Console.WriteLine($"  Класс: {carClass}");
        }
    }

    class Driver
    {
        private string licenseNumber;   // Номер водительского удостоверения
        private string fullName;        // ФИО
        private DateTime birthDate;     // Дата рождения
        private int experience;         // Стаж вождения (лет)
        private string phone;           // Телефон
        private Car car;                // Автомобиль (закрепленный)
        private List<Order> orders;     // Выполненные заказы

        public Driver(string licenseNumber, string fullName, DateTime birthDate, int experience, string phone)
        {
            this.licenseNumber = licenseNumber;
            this.fullName = fullName;
            this.birthDate = birthDate;
            this.experience = experience;
            this.phone = phone;
            this.orders = new List<Order>();
        }

        public string LicenseNumber { get { return licenseNumber; } }
        public string FullName { get { return fullName; } }
        public DateTime BirthDate { get { return birthDate; } }
        public int Experience { get { return experience; } }
        public string Phone { get { return phone; } }
        public Car Car { get { return car; } set { car = value; } }
        public List<Order> Orders { get { return orders; } }

        public int GetAge()
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }

        public int GetOrdersCount()
        {
            return orders.Count;
        }

        public int GetOrdersCountByDate(DateTime date)
        {
            int count = 0;
            foreach (Order o in orders)
            {
                if (o.OrderDate.Date == date.Date)
                    count++;
            }
            return count;
        }

        public void AddOrder(Order order)
        {
            orders.Add(order);
        }

        public void ShowInfo()
        {
            Console.WriteLine($"  Водитель: {fullName}, {GetAge()} лет");
            Console.WriteLine($"  ВУ: {licenseNumber}, стаж: {experience} лет");
            Console.WriteLine($"  Телефон: {phone}");
            if (car != null)
                Console.WriteLine($"  Автомобиль: {car.Brand} {car.Model} ({car.LicensePlate})");
            else
                Console.WriteLine($"  Автомобиль: не назначен");
            Console.WriteLine($"  Выполнено заказов: {orders.Count}");
        }

        public void ShowOrders()
        {
            if (orders.Count == 0)
            {
                Console.WriteLine($"  У водителя {fullName} нет выполненных заказов.");
                return;
            }
            Console.WriteLine($"\n  Заказы водителя {fullName}:");
            foreach (Order o in orders)
            {
                Console.WriteLine($"    - {o.OrderDate:dd.MM.yyyy HH:mm}: {o.FromAddress} -> {o.ToAddress}, {o.Cost:C}, клиент: {o.Customer.FullName}");
            }
        }
    }

    class Customer
    {
        private string phoneNumber;     // Номер телефона
        private string fullName;        // ФИО
        private string address;         // Адрес проживания
        private int rideCount;          // Количество поездок
        private decimal totalSpent;     // Всего потрачено

        public Customer(string phoneNumber, string fullName, string address)
        {
            this.phoneNumber = phoneNumber;
            this.fullName = fullName;
            this.address = address;
            this.rideCount = 0;
            this.totalSpent = 0;
        }

        public string PhoneNumber { get { return phoneNumber; } }
        public string FullName { get { return fullName; } }
        public string Address { get { return address; } }
        public int RideCount { get { return rideCount; } }
        public decimal TotalSpent { get { return totalSpent; } }

        public void AddRide(decimal cost)
        {
            rideCount++;
            totalSpent += cost;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"  Клиент: {fullName}");
            Console.WriteLine($"  Телефон: {phoneNumber}");
            Console.WriteLine($"  Адрес: {address}");
            Console.WriteLine($"  Всего поездок: {rideCount}, потрачено: {totalSpent:C}");
        }
    }

    class Order
    {
        private static int nextId = 1000;
        
        private int orderId;            // Номер заказа
        private Customer customer;      // Клиент
        private Driver driver;          // Водитель
        private Car car;                // Автомобиль
        private DateTime orderDate;     // Дата и время заказа
        private string fromAddress;     // Адрес подачи
        private string toAddress;       // Адрес назначения
        private decimal distance;       // Расстояние (км)
        private decimal cost;           // Стоимость поездки
        private string status;          // Статус заказа

        public Order(Customer customer, Driver driver, Car car, DateTime orderDate,
                     string fromAddress, string toAddress, decimal distance, decimal cost)
        {
            this.orderId = nextId++;
            this.customer = customer;
            this.driver = driver;
            this.car = car;
            this.orderDate = orderDate;
            this.fromAddress = fromAddress;
            this.toAddress = toAddress;
            this.distance = distance;
            this.cost = cost;
            this.status = "Выполнен";
        }

        public int OrderId { get { return orderId; } }
        public Customer Customer { get { return customer; } }
        public Driver Driver { get { return driver; } }
        public Car Car { get { return car; } }
        public DateTime OrderDate { get { return orderDate; } }
        public string FromAddress { get { return fromAddress; } }
        public string ToAddress { get { return toAddress; } }
        public decimal Distance { get { return distance; } }
        public decimal Cost { get { return cost; } }
        public string Status { get { return status; } }

        public void ShowInfo()
        {
            Console.WriteLine($"\n=== ЗАКАЗ №{orderId} ===");
            Console.WriteLine($"  Дата и время: {orderDate:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"  Клиент: {customer.FullName} ({customer.PhoneNumber})");
            Console.WriteLine($"  Водитель: {driver.FullName}");
            Console.WriteLine($"  Автомобиль: {car.Brand} {car.Model} ({car.LicensePlate})");
            Console.WriteLine($"  Откуда: {fromAddress}");
            Console.WriteLine($"  Куда: {toAddress}");
            Console.WriteLine($"  Расстояние: {distance} км");
            Console.WriteLine($"  Стоимость: {cost:C}");
            Console.WriteLine($"  Статус: {status}");
        }
    }

    class TaxiSystem
    {
        static Dictionary<string, Car> cars;                // Автомобили по госномеру
        static Dictionary<string, Driver> drivers;          // Водители по номеру ВУ
        static Dictionary<string, Customer> customers;      // Клиенты по телефону
        static List<Order> orders;                          // Все заказы

        static TaxiSystem()
        {
            cars = new Dictionary<string, Car>();
            drivers = new Dictionary<string, Driver>();
            customers = new Dictionary<string, Customer>();
            orders = new List<Order>();
        }

        static void AddCar(string licensePlate, string brand, string model, int year, string color, string carClass)
        {
            if (!cars.ContainsKey(licensePlate))
            {
                Car c = new Car(licensePlate, brand, model, year, color, carClass);
                cars.Add(licensePlate, c);
                Console.WriteLine($"Автомобиль {brand} {model} (госномер {licensePlate}) добавлен.");
            }
            else
            {
                Console.WriteLine($"Автомобиль с госномером {licensePlate} уже существует.");
            }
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
            Console.Write("Введите цвет: ");
            string color = Console.ReadLine();
            Console.Write("Введите класс (Эконом/Комфорт/Бизнес): ");
            string carClass = Console.ReadLine();
            AddCar(plate, brand, model, year, color, carClass);
        }

        static void AddDriver(string licenseNumber, string fullName, DateTime birthDate, int experience, string phone)
        {
            if (!drivers.ContainsKey(licenseNumber))
            {
                Driver d = new Driver(licenseNumber, fullName, birthDate, experience, phone);
                drivers.Add(licenseNumber, d);
                Console.WriteLine($"Водитель {fullName} добавлен.");
            }
            else
            {
                Console.WriteLine($"Водитель с ВУ {licenseNumber} уже существует.");
            }
        }

        static void AddDriverInteractive()
        {
            Console.Write("Введите номер водительского удостоверения: ");
            string license = Console.ReadLine();
            Console.Write("Введите ФИО водителя: ");
            string name = Console.ReadLine();
            Console.Write("Введите дату рождения (ГГГГ-ММ-ДД): ");
            DateTime birth = DateTime.Parse(Console.ReadLine());
            Console.Write("Введите стаж вождения (лет): ");
            int experience = int.Parse(Console.ReadLine());
            Console.Write("Введите телефон: ");
            string phone = Console.ReadLine();
            AddDriver(license, name, birth, experience, phone);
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

        static void AssignCarToDriver(string licenseNumber, string licensePlate)
        {
            if (!drivers.ContainsKey(licenseNumber))
            {
                Console.WriteLine($"Водитель с ВУ {licenseNumber} не найден.");
                return;
            }
            if (!cars.ContainsKey(licensePlate))
            {
                Console.WriteLine($"Автомобиль с госномером {licensePlate} не найден.");
                return;
            }

            Driver driver = drivers[licenseNumber];
            Car car = cars[licensePlate];
           
            foreach (Driver d in drivers.Values)
            {
                if (d.Car != null && d.Car.LicensePlate == licensePlate)
                {
                    Console.WriteLine($"Автомобиль {licensePlate} уже закреплен за водителем {d.FullName}.");
                    return;
                }
            }
            
            driver.Car = car;
            Console.WriteLine($"Автомобиль {car.Brand} {car.Model} закреплен за водителем {driver.FullName}.");
        }

        static void AssignCarToDriverInteractive()
        {
            Console.Write("Введите номер ВУ водителя: ");
            string license = Console.ReadLine();
            Console.Write("Введите госномер автомобиля: ");
            string plate = Console.ReadLine();
            AssignCarToDriver(license, plate);
        }

        static void CreateOrder(string customerPhone, string driverLicense,
                                 string fromAddress, string toAddress, decimal distance, decimal cost)
        {
            if (!customers.ContainsKey(customerPhone))
            {
                Console.WriteLine($"Клиент с телефоном {customerPhone} не найден.");
                return;
            }
            if (!drivers.ContainsKey(driverLicense))
            {
                Console.WriteLine($"Водитель с ВУ {driverLicense} не найден.");
                return;
            }

            Customer customer = customers[customerPhone];
            Driver driver = drivers[driverLicense];
            
            if (driver.Car == null)
            {
                Console.WriteLine($"У водителя {driver.FullName} нет закрепленного автомобиля.");
                return;
            }

            Order order = new Order(customer, driver, driver.Car, DateTime.Now, 
                                     fromAddress, toAddress, distance, cost);
            orders.Add(order);
            driver.AddOrder(order);
            customer.AddRide(cost);
            
            Console.WriteLine($"\nЗаказ №{order.OrderId} создан.");
            order.ShowInfo();
        }

        static void CreateOrderInteractive()
        {
            Console.Write("Введите телефон клиента: ");
            string customerPhone = Console.ReadLine();
            Console.Write("Введите номер ВУ водителя: ");
            string driverLicense = Console.ReadLine();
            Console.Write("Введите адрес подачи: ");
            string from = Console.ReadLine();
            Console.Write("Введите адрес назначения: ");
            string to = Console.ReadLine();
            Console.Write("Введите расстояние (км): ");
            decimal distance = decimal.Parse(Console.ReadLine());
            Console.Write("Введите стоимость поездки: ");
            decimal cost = decimal.Parse(Console.ReadLine());
            CreateOrder(customerPhone, driverLicense, from, to, distance, cost);
        }

        static void ShowOrdersByDate(DateTime date)
        {
            Console.WriteLine($"\n=== ЗАКАЗЫ ЗА {date:dd.MM.yyyy} ===");
            
            List<Order> ordersByDate = new List<Order>();
            foreach (Order o in orders)
            {
                if (o.OrderDate.Date == date.Date)
                    ordersByDate.Add(o);
            }
            
            if (ordersByDate.Count == 0)
            {
                Console.WriteLine("  Заказов в этот день не было.");
                return;
            }
            
            Console.WriteLine($"  Всего заказов: {ordersByDate.Count}");
            Console.WriteLine($"\n  Список заказов:");
            foreach (Order o in ordersByDate)
            {
                Console.WriteLine($"    - Заказ №{o.OrderId}: {o.OrderDate:HH:mm}, {o.FromAddress} -> {o.ToAddress}, {o.Cost:C}, водитель: {o.Driver.FullName}");
            }
            
            Console.WriteLine($"\n  Статистика по водителям:");
            Dictionary<string, int> driverStats = new Dictionary<string, int>();
            foreach (Order o in ordersByDate)
            {
                if (driverStats.ContainsKey(o.Driver.FullName))
                    driverStats[o.Driver.FullName]++;
                else
                    driverStats.Add(o.Driver.FullName, 1);
            }
            foreach (var pair in driverStats)
            {
                Console.WriteLine($"    - {pair.Key}: {pair.Value} заказ(ов)");
            }
            
            decimal totalRevenue = 0;
            foreach (Order o in ordersByDate)
                totalRevenue += o.Cost;
            Console.WriteLine($"\n  Общая выручка за день: {totalRevenue:C}");
        }

        static void ShowOrdersByDateInteractive()
        {
            Console.Write("Введите дату (ГГГГ-ММ-ДД): ");
            DateTime date = DateTime.Parse(Console.ReadLine());
            ShowOrdersByDate(date);
        }

        static void ShowAllDrivers()
        {
            if (drivers.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных водителей.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ ВОДИТЕЛИ ===");
            foreach (Driver d in drivers.Values)
            {
                d.ShowInfo();
                Console.WriteLine();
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

        static void ShowAllOrders()
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("Нет выполненных заказов.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ ЗАКАЗЫ ===");
            foreach (Order o in orders)
            {
                o.ShowInfo();
            }
        }

        static void ShowDriverOrders(string licenseNumber)
        {
            if (!drivers.ContainsKey(licenseNumber))
            {
                Console.WriteLine($"Водитель с ВУ {licenseNumber} не найден.");
                return;
            }
            drivers[licenseNumber].ShowOrders();
        }

        static void ShowDriverOrdersInteractive()
        {
            Console.Write("Введите номер ВУ водителя: ");
            string license = Console.ReadLine();
            ShowDriverOrders(license);
        }

        static void ShowCustomerOrders(string phoneNumber)
        {
            if (!customers.ContainsKey(phoneNumber))
            {
                Console.WriteLine($"Клиент с телефоном {phoneNumber} не найден.");
                return;
            }

            Customer customer = customers[phoneNumber];
            Console.WriteLine($"\n=== ЗАКАЗЫ КЛИЕНТА {customer.FullName} ===");
            
            bool found = false;
            foreach (Order o in orders)
            {
                if (o.Customer.PhoneNumber == phoneNumber)
                {
                    found = true;
                    Console.WriteLine($"  {o.OrderDate:dd.MM.yyyy HH:mm}: {o.FromAddress} -> {o.ToAddress}, {o.Cost:C}, водитель: {o.Driver.FullName}");
                }
            }
            
            if (!found)
            {
                Console.WriteLine("  У клиента нет заказов.");
            }
        }

        static void ShowCustomerOrdersInteractive()
        {
            Console.Write("Введите телефон клиента: ");
            string phone = Console.ReadLine();
            ShowCustomerOrders(phone);
        }

        static void ShowTotalStatistics()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║           ОБЩАЯ СТАТИСТИКА ТАКСИ              ║");
            Console.WriteLine("╠════════════════════════════════════════════════╣");
            Console.WriteLine($"║  Всего автомобилей: {cars.Count,-23}║");
            Console.WriteLine($"║  Всего водителей: {drivers.Count,-24}║");
            Console.WriteLine($"║  Всего клиентов: {customers.Count,-24}║");
            Console.WriteLine($"║  Всего заказов: {orders.Count,-25}║");
            
            decimal totalRevenue = 0;
            foreach (Order o in orders)
                totalRevenue += o.Cost;
            Console.WriteLine($"║  Общая выручка: {totalRevenue,-25:C}║");
            
            decimal totalDistance = 0;
            foreach (Order o in orders)
                totalDistance += o.Distance;
            Console.WriteLine($"║  Общий километраж: {totalDistance,-22:F0} км║");
            
            if (orders.Count > 0)
            {
                Console.WriteLine($"║  Средняя стоимость заказа: {totalRevenue / orders.Count,-20:F2} ₽║");
                Console.WriteLine($"║  Среднее расстояние: {totalDistance / orders.Count,-21:F1} км║");
            }
            
            Console.WriteLine("╚════════════════════════════════════════════════╝");
        }

        static void EditDriver(string licenseNumber, string phone, int experience)
        {
            if (!drivers.ContainsKey(licenseNumber))
            {
                Console.WriteLine($"Водитель с ВУ {licenseNumber} не найден.");
                return;
            }
            
            Driver driver = drivers[licenseNumber];
            if (!string.IsNullOrEmpty(phone))
                driver.GetType().GetField("phone", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(driver, phone);
            if (experience > 0)
                driver.GetType().GetField("experience", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(driver, experience);
            
            Console.WriteLine($"Данные водителя {driver.FullName} обновлены.");
        }

        static void Main()
        {
            AddCar("А777АА77", "Toyota", "Camry", 2020, "Серебристый", "Комфорт");
            AddCar("В222ВВ77", "Hyundai", "Solaris", 2019, "Белый", "Эконом");
            AddCar("С333СС77", "KIA", "Rio", 2021, "Красный", "Эконом");
            AddCar("М444ММ77", "Mercedes-Benz", "E-Class", 2022, "Черный", "Бизнес");
            
            AddDriver("1234567890", "Кузнецов Дмитрий Николаевич", new DateTime(1985, 5, 15), 12, "+7-916-123-45-67");
            AddDriver("0987654321", "Смирнова Анна Викторовна", new DateTime(1990, 3, 22), 7, "+7-915-987-65-43");
            AddDriver("5555555555", "Васильев Олег Петрович", new DateTime(1980, 11, 8), 18, "+7-903-555-12-34");
            
            AddCustomer("+7-916-111-22-33", "Иванов Иван Петрович", "ул. Ленина, д. 10");
            AddCustomer("+7-915-444-55-66", "Петрова Мария Сергеевна", "ул. Гагарина, д. 25");
            AddCustomer("+7-903-777-88-99", "Сидоров Алексей Владимирович", "пр. Мира, д. 8");
            
            AssignCarToDriver("1234567890", "А777АА77");
            AssignCarToDriver("0987654321", "В222ВВ77");
            AssignCarToDriver("5555555555", "С333СС77");
            
            CreateOrder("+7-916-111-22-33", "1234567890", "ул. Ленина, д. 10", "ул. Гагарина, д. 25", 5.5m, 350m);
            CreateOrder("+7-915-444-55-66", "0987654321", "ул. Гагарина, д. 25", "ул. Пушкина, д. 15", 3.2m, 220m);
            CreateOrder("+7-903-777-88-99", "5555555555", "пр. Мира, д. 8", "ул. Ленина, д. 10", 4.8m, 300m);
            
            Order yesterdayOrder = new Order(customers["+7-916-111-22-33"], drivers["1234567890"], cars["А777АА77"], 
                                             DateTime.Today.AddDays(-1).AddHours(9), "ул. Ленина, д. 10", "ж/д вокзал", 8.0m, 480m);
            orders.Add(yesterdayOrder);
            drivers["1234567890"].AddOrder(yesterdayOrder);
            customers["+7-916-111-22-33"].AddRide(480m);
            
            Order yesterdayOrder2 = new Order(customers["+7-915-444-55-66"], drivers["0987654321"], cars["В222ВВ77"], 
                                              DateTime.Today.AddDays(-1).AddHours(14), "ул. Гагарина, д. 25", "аэропорт", 15.0m, 900m);
            orders.Add(yesterdayOrder2);
            drivers["0987654321"].AddOrder(yesterdayOrder2);
            customers["+7-915-444-55-66"].AddRide(900m);

            int choice = -1;
            do
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine("║                    ТАКСИ                        ║");
                Console.WriteLine("╠════════════════════════════════════════════════╣");
                Console.WriteLine("║  1 - Добавить автомобиль                       ║");
                Console.WriteLine("║  2 - Добавить водителя                         ║");
                Console.WriteLine("║  3 - Добавить клиента                          ║");
                Console.WriteLine("║  4 - Назначить автомобиль водителю            ║");
                Console.WriteLine("║  5 - Создать заказ (поездку)                   ║");
                Console.WriteLine("║  6 - Подсчет заказов за заданный день         ║");
                Console.WriteLine("║  7 - Показать всех водителей                   ║");
                Console.WriteLine("║  8 - Показать всех клиентов                    ║");
                Console.WriteLine("║  9 - Показать все автомобили                   ║");
                Console.WriteLine("║ 10 - Показать все заказы                       ║");
                Console.WriteLine("║ 11 - Показать заказы водителя                  ║");
                Console.WriteLine("║ 12 - Показать заказы клиента                   ║");
                Console.WriteLine("║ 13 - Показать общую статистику                 ║");
                Console.WriteLine("║  0 - Выйти                                     ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.Write("Ваш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1: AddCarInteractive(); break;
                    case 2: AddDriverInteractive(); break;
                    case 3: AddCustomerInteractive(); break;
                    case 4: AssignCarToDriverInteractive(); break;
                    case 5: CreateOrderInteractive(); break;
                    case 6: ShowOrdersByDateInteractive(); break;
                    case 7: ShowAllDrivers(); break;
                    case 8: ShowAllCustomers(); break;
                    case 9: ShowAllCars(); break;
                    case 10: ShowAllOrders(); break;
                    case 11: ShowDriverOrdersInteractive(); break;
                    case 12: ShowCustomerOrdersInteractive(); break;
                    case 13: ShowTotalStatistics(); break;
                    case 0: Console.WriteLine("Выход из программы. До свидания!"); break;
                    default: Console.WriteLine("Неверный выбор. Попробуйте снова."); break;
                }
            } while (choice != 0);
        }
    }
}