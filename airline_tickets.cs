using System;
using System.Collections.Generic;

// 5.5. Авиабилеты
// Сущности: Рейсы (Flights), Аэропорты (Airports), 
//          Клиенты (Customers), Билеты (Tickets)
// Функции: Добавление сущностей, оформление продажи билетов,
//          подсчет суммы выручки за билеты

namespace AirlineTicketsApp
{
    class Airport
    {
        private string code;       
        private string name;    
        private string city;        

        public Airport(string code, string name, string city)
        {
            this.code = code.ToUpper();
            this.name = name;
            this.city = city;
        }

        public string Code { get { return code; } }
        public string Name { get { return name; } }
        public string City { get { return city; } }

        public override string ToString()
        {
            return $"{code} - {city} ({name})";
        }
    }

    class Flight
    {
        private string flightNumber;    
        private Airport departureAirport;
        private Airport arrivalAirport;
        private DateTime departureTime;
        private DateTime arrivalTime;
        private int totalSeats;         // Всего мест
        private int availableSeats;     // Свободных мест
        private decimal basePrice;      // Базовая цена билета

        public Flight(string flightNumber, Airport departure, Airport arrival,
                      DateTime departureTime, DateTime arrivalTime, 
                      int totalSeats, decimal basePrice)
        {
            this.flightNumber = flightNumber;
            this.departureAirport = departure;
            this.arrivalAirport = arrival;
            this.departureTime = departureTime;
            this.arrivalTime = arrivalTime;
            this.totalSeats = totalSeats;
            this.availableSeats = totalSeats;
            this.basePrice = basePrice;
        }

        public string FlightNumber { get { return flightNumber; } }
        public Airport DepartureAirport { get { return departureAirport; } }
        public Airport ArrivalAirport { get { return arrivalAirport; } }
        public DateTime DepartureTime { get { return departureTime; } }
        public DateTime ArrivalTime { get { return arrivalTime; } }
        public int TotalSeats { get { return totalSeats; } }
        public int AvailableSeats { get { return availableSeats; } set { availableSeats = value; } }
        public decimal BasePrice { get { return basePrice; } }

        public bool HasAvailableSeats()
        {
            return availableSeats > 0;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"\nРейс {flightNumber}:");
            Console.WriteLine($"  {departureAirport.Code} ({departureAirport.City}) -> {arrivalAirport.Code} ({arrivalAirport.City})");
            Console.WriteLine($"  Вылет: {departureTime:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"  Прилет: {arrivalTime:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"  Свободно мест: {availableSeats}/{totalSeats}");
            Console.WriteLine($"  Цена билета: {basePrice:C}");
        }
    }

    class Customer
    {
        private string passportNumber; 
        private string fullName;        
        private string phone;      

        public Customer(string passportNumber, string fullName, string phone)
        {
            this.passportNumber = passportNumber;
            this.fullName = fullName;
            this.phone = phone;
        }

        public string PassportNumber { get { return passportNumber; } }
        public string FullName { get { return fullName; } }
        public string Phone { get { return phone; } }

        public override string ToString()
        {
            return $"{fullName} (паспорт: {passportNumber})";
        }
    }

    class Ticket
    {
        private string ticketNumber;    
        private Flight flight;
        private Customer customer;
        private int seatNumber;        
        private decimal price;       
        private DateTime saleDate;      // Дата продажи

        private static int nextTicketNumber = 10000;

        public Ticket(Flight flight, Customer customer, int seatNumber, decimal price)
        {
            this.ticketNumber = (nextTicketNumber++).ToString();
            this.flight = flight;
            this.customer = customer;
            this.seatNumber = seatNumber;
            this.price = price;
            this.saleDate = DateTime.Today;
        }

        public string TicketNumber { get { return ticketNumber; } }
        public Flight Flight { get { return flight; } }
        public Customer Customer { get { return customer; } }
        public int SeatNumber { get { return seatNumber; } }
        public decimal Price { get { return price; } }
        public DateTime SaleDate { get { return saleDate; } }

        public void ShowInfo()
        {
            Console.WriteLine($"\n=== БИЛЕТ №{ticketNumber} ===");
            Console.WriteLine($"Пассажир: {customer.FullName}");
            Console.WriteLine($"Паспорт: {customer.PassportNumber}");
            Console.WriteLine($"Телефон: {customer.Phone}");
            Console.WriteLine($"Рейс: {flight.FlightNumber}");
            Console.WriteLine($"Маршрут: {flight.DepartureAirport.City} -> {flight.ArrivalAirport.City}");
            Console.WriteLine($"Дата вылета: {flight.DepartureTime:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Место: {seatNumber}");
            Console.WriteLine($"Цена: {price:C}");
            Console.WriteLine($"Дата продажи: {saleDate:dd.MM.yyyy}");
        }
    }

    class AirlineSystem
    {
        static Dictionary<string, Airport> airports;        
        static Dictionary<string, Flight> flights;       
        static Dictionary<string, Customer> customers;    
        static List<Ticket> tickets;                      
        static int currentSeat;                           

        static AirlineSystem()
        {
            airports = new Dictionary<string, Airport>();
            flights = new Dictionary<string, Flight>();
            customers = new Dictionary<string, Customer>();
            tickets = new List<Ticket>();
            currentSeat = 1;
        }

        static void AddAirport(string code, string name, string city)
        {
            code = code.ToUpper();
            if (!airports.ContainsKey(code))
            {
                Airport a = new Airport(code, name, city);
                airports.Add(code, a);
                Console.WriteLine($"Аэропорт {code} ({city}) добавлен.");
            }
            else
            {
                Console.WriteLine($"Аэропорт с кодом {code} уже существует.");
            }
        }

        static void AddAirportInteractive()
        {
            Console.Write("Введите код аэропорта (например, SVO): ");
            string code = Console.ReadLine();
            Console.Write("Введите полное название аэропорта: ");
            string name = Console.ReadLine();
            Console.Write("Введите город: ");
            string city = Console.ReadLine();
            AddAirport(code, name, city);
        }

        static void AddFlight(string flightNumber, string departureCode, string arrivalCode,
                              DateTime departureTime, DateTime arrivalTime,
                              int totalSeats, decimal basePrice)
        {
            if (!airports.ContainsKey(departureCode.ToUpper()))
            {
                Console.WriteLine($"Аэропорт отправления {departureCode} не найден.");
                return;
            }
            if (!airports.ContainsKey(arrivalCode.ToUpper()))
            {
                Console.WriteLine($"Аэропорт прибытия {arrivalCode} не найден.");
                return;
            }
            if (flights.ContainsKey(flightNumber))
            {
                Console.WriteLine($"Рейс {flightNumber} уже существует.");
                return;
            }
            if (arrivalTime <= departureTime)
            {
                Console.WriteLine("Время прибытия должно быть позже времени отправления.");
                return;
            }

            Airport dep = airports[departureCode.ToUpper()];
            Airport arr = airports[arrivalCode.ToUpper()];
            Flight f = new Flight(flightNumber, dep, arr, departureTime, arrivalTime, totalSeats, basePrice);
            flights.Add(flightNumber, f);
            Console.WriteLine($"Рейс {flightNumber} добавлен.");
        }

        static void AddFlightInteractive()
        {
            Console.Write("Введите номер рейса (например, SU1234): ");
            string number = Console.ReadLine();
            Console.Write("Введите код аэропорта отправления: ");
            string depCode = Console.ReadLine();
            Console.Write("Введите код аэропорта прибытия: ");
            string arrCode = Console.ReadLine();
            
            Console.Write("Введите дату и время вылета (ГГГГ-ММ-ДД ЧЧ:ММ): ");
            DateTime depTime = DateTime.Parse(Console.ReadLine());
            Console.Write("Введите дату и время прилета (ГГГГ-ММ-ДД ЧЧ:ММ): ");
            DateTime arrTime = DateTime.Parse(Console.ReadLine());
            
            Console.Write("Введите количество мест на рейсе: ");
            int seats = int.Parse(Console.ReadLine());
            Console.Write("Введите базовую цену билета: ");
            decimal price = decimal.Parse(Console.ReadLine());
            
            AddFlight(number, depCode, arrCode, depTime, arrTime, seats, price);
        }

        static void AddCustomer(string passportNumber, string fullName, string phone)
        {
            if (!customers.ContainsKey(passportNumber))
            {
                Customer c = new Customer(passportNumber, fullName, phone);
                customers.Add(passportNumber, c);
                Console.WriteLine($"Клиент {fullName} добавлен.");
            }
            else
            {
                Console.WriteLine($"Клиент с паспортом {passportNumber} уже существует.");
            }
        }

        static void AddCustomerInteractive()
        {
            Console.Write("Введите номер паспорта: ");
            string passport = Console.ReadLine();
            Console.Write("Введите ФИО: ");
            string name = Console.ReadLine();
            Console.Write("Введите телефон: ");
            string phone = Console.ReadLine();
            AddCustomer(passport, name, phone);
        }

        static void SellTicket(string flightNumber, string passportNumber)
        {
            if (!flights.ContainsKey(flightNumber))
            {
                Console.WriteLine($"Рейс {flightNumber} не найден.");
                return;
            }

            if (!customers.ContainsKey(passportNumber))
            {
                Console.WriteLine($"Клиент с паспортом {passportNumber} не найден.");
                Console.WriteLine("Сначала добавьте клиента через пункт меню 3.");
                return;
            }
            
            Flight flight = flights[flightNumber];
            Customer customer = customers[passportNumber];

            if (!flight.HasAvailableSeats())
            {
                Console.WriteLine($"На рейс {flightNumber} нет свободных мест.");
                return;
            }
   
            if (flight.DepartureTime < DateTime.Now)
            {
                Console.WriteLine($"Рейс {flightNumber} уже вылетел. Продажа билетов невозможна.");
                return;
            }
            
            int seatNumber = flight.TotalSeats - flight.AvailableSeats + 1;

            Ticket ticket = new Ticket(flight, customer, seatNumber, flight.BasePrice);
            tickets.Add(ticket);

            flight.AvailableSeats--;
            
            Console.WriteLine($"\nБилет успешно оформлен!");
            ticket.ShowInfo();
        }

        static void SellTicketInteractive()
        {
            Console.Write("Введите номер рейса: ");
            string flight = Console.ReadLine();
            Console.Write("Введите номер паспорта клиента: ");
            string passport = Console.ReadLine();
            SellTicket(flight, passport);
        }

        static void ShowRevenue()
        {
            if (tickets.Count == 0)
            {
                Console.WriteLine("Нет проданных билетов. Выручка: 0 руб.");
                return;
            }
            
            decimal totalRevenue = 0;
            Console.WriteLine("\n=== ВЫРУЧКА ОТ ПРОДАЖИ БИЛЕТОВ ===");
            Console.WriteLine($"\nПродано билетов: {tickets.Count}");

            Dictionary<string, decimal> revenueByFlight = new Dictionary<string, decimal>();
            Dictionary<string, int> countByFlight = new Dictionary<string, int>();
            
            foreach (Ticket t in tickets)
            {
                totalRevenue += t.Price;
                
                if (revenueByFlight.ContainsKey(t.Flight.FlightNumber))
                {
                    revenueByFlight[t.Flight.FlightNumber] += t.Price;
                    countByFlight[t.Flight.FlightNumber]++;
                }
                else
                {
                    revenueByFlight.Add(t.Flight.FlightNumber, t.Price);
                    countByFlight.Add(t.Flight.FlightNumber, 1);
                }
            }
            
            Console.WriteLine("\nДетализация по рейсам:");
            foreach (var pair in revenueByFlight)
            {
                Console.WriteLine($"  Рейс {pair.Key}: {countByFlight[pair.Key]} бил. на сумму {pair.Value:C}");
            }
            
            Console.WriteLine($"\nОБЩАЯ ВЫРУЧКА: {totalRevenue:C}");
        }

        static void ShowAllFlights()
        {
            if (flights.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных рейсов.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ РЕЙСЫ ===");
            foreach (var pair in flights)
            {
                pair.Value.ShowInfo();
            }
        }

        static void ShowAllCustomers()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных клиентов.");
                return;
            }
            Console.WriteLine("\n=== КЛИЕНТЫ ===");
            foreach (var pair in customers)
            {
                Console.WriteLine(pair.Value.ToString());
                Console.WriteLine($"  Телефон: {pair.Value.Phone}");
            }
        }

        static void ShowAllTickets()
        {
            if (tickets.Count == 0)
            {
                Console.WriteLine("Нет проданных билетов.");
                return;
            }
            Console.WriteLine("\n=== ПРОДАННЫЕ БИЛЕТЫ ===");
            foreach (Ticket t in tickets)
            {
                t.ShowInfo();
            }
        }

        static void ShowCustomerTickets(string passportNumber)
        {
            if (!customers.ContainsKey(passportNumber))
            {
                Console.WriteLine($"Клиент с паспортом {passportNumber} не найден.");
                return;
            }
            
            Customer customer = customers[passportNumber];
            Console.WriteLine($"\n=== БИЛЕТЫ КЛИЕНТА {customer.FullName} ===");
            
            bool found = false;
            foreach (Ticket t in tickets)
            {
                if (t.Customer.PassportNumber == passportNumber)
                {
                    found = true;
                    Console.WriteLine($"  Билет №{t.TicketNumber}: рейс {t.Flight.FlightNumber}, " +
                                      $"{t.Flight.DepartureAirport.City} -> {t.Flight.ArrivalAirport.City}, " +
                                      $"место {t.SeatNumber}, {t.Price:C}");
                }
            }
            
            if (!found)
            {
                Console.WriteLine("У клиента нет купленных билетов.");
            }
        }

        static void ShowCustomerTicketsInteractive()
        {
            Console.Write("Введите номер паспорта клиента: ");
            string passport = Console.ReadLine();
            ShowCustomerTickets(passport);
        }

        static void ShowAvailableSeats(string flightNumber)
        {
            if (!flights.ContainsKey(flightNumber))
            {
                Console.WriteLine($"Рейс {flightNumber} не найден.");
                return;
            }
            
            Flight flight = flights[flightNumber];
            Console.WriteLine($"\n=== РЕЙС {flightNumber} ===");
            flight.ShowInfo();
            
            if (flight.AvailableSeats > 0)
            {
                Console.WriteLine($"\nСвободные места: {flight.AvailableSeats}");
            }
            else
            {
                Console.WriteLine("\nСвободных мест нет.");
            }
        }

        static void ShowAvailableSeatsInteractive()
        {
            Console.Write("Введите номер рейса: ");
            string number = Console.ReadLine();
            ShowAvailableSeats(number);
        }

        static void ShowAllAirports()
        {
            if (airports.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных аэропортов.");
                return;
            }
            Console.WriteLine("\n=== АЭРОПОРТЫ ===");
            foreach (var pair in airports)
            {
                Console.WriteLine(pair.Value.ToString());
            }
        }

        static void Main()
        {
            AddAirport("SVO", "Шереметьево", "Москва");
            AddAirport("DME", "Домодедово", "Москва");
            AddAirport("LED", "Пулково", "Санкт-Петербург");
            AddAirport("KZN", "Казань", "Казань");
            AddAirport("AER", "Сочи", "Сочи");
            
            AddFlight("SU1234", "SVO", "LED", 
                      DateTime.Today.AddDays(3).AddHours(10), 
                      DateTime.Today.AddDays(3).AddHours(11).AddMinutes(30),
                      150, 4500m);
            
            AddFlight("SU5678", "DME", "KZN", 
                      DateTime.Today.AddDays(5).AddHours(14), 
                      DateTime.Today.AddDays(5).AddHours(16),
                      120, 3800m);
            
            AddFlight("SU9012", "LED", "SVO", 
                      DateTime.Today.AddDays(2).AddHours(8), 
                      DateTime.Today.AddDays(2).AddHours(9).AddMinutes(30),
                      150, 4500m);
            
            AddFlight("SU3456", "SVO", "AER", 
                      DateTime.Today.AddDays(7).AddHours(9), 
                      DateTime.Today.AddDays(7).AddHours(11).AddMinutes(15),
                      180, 7500m);

            AddCustomer("4512 345678", "Иванов Иван Петрович", "+7-916-123-45-67");
            AddCustomer("4512 876543", "Петрова Мария Сергеевна", "+7-915-987-65-43");

            SellTicket("SU1234", "4512 345678");
            SellTicket("SU9012", "4512 876543");

            int choice = -1;
            do
            {
                Console.WriteLine("\n╔══════════════════════════════════════════════╗");
                Console.WriteLine("║                АВИАБИЛЕТЫ                      ║");
                Console.WriteLine("╠════════════════════════════════════════════════╣");
                Console.WriteLine("║  1 - Добавить аэропорт                         ║");
                Console.WriteLine("║  2 - Добавить рейс                             ║");
                Console.WriteLine("║  3 - Добавить клиента                          ║");
                Console.WriteLine("║  4 - Оформить продажу билета                   ║");
                Console.WriteLine("║  5 - Подсчитать сумму выручки                  ║");
                Console.WriteLine("║  6 - Показать все рейсы                        ║");
                Console.WriteLine("║  7 - Показать всех клиентов                    ║");
                Console.WriteLine("║  8 - Показать все билеты                       ║");
                Console.WriteLine("║  9 - Показать билеты клиента                   ║");
                Console.WriteLine("║ 10 - Свободные места на рейс                   ║");
                Console.WriteLine("║ 11 - Показать все аэропорты                    ║");
                Console.WriteLine("║  0 - Выйти                                     ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.Write("Ваш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1: AddAirportInteractive(); break;
                    case 2: AddFlightInteractive(); break;
                    case 3: AddCustomerInteractive(); break;
                    case 4: SellTicketInteractive(); break;
                    case 5: ShowRevenue(); break;
                    case 6: ShowAllFlights(); break;
                    case 7: ShowAllCustomers(); break;
                    case 8: ShowAllTickets(); break;
                    case 9: ShowCustomerTicketsInteractive(); break;
                    case 10: ShowAvailableSeatsInteractive(); break;
                    case 11: ShowAllAirports(); break;
                    case 0: Console.WriteLine("Выход из программы. До свидания!"); break;
                    default: Console.WriteLine("Неверный выбор. Попробуйте снова."); break;
                }
            } while (choice != 0);
        }
    }
}