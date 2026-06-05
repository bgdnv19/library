using System;
using System.Collections.Generic;

// 5.4. Аэроперевозки
// Сущности: Рейсы (Flights), Аэропорты (Airports), 
//          Отправление (Departures), Прибытие (Arrivals)
// Функции: Добавление и редактирование сущностей,
//          определение вылетевших, но не прибывших рейсов

namespace AirportApp
{
    enum FlightStatus
    {
        Scheduled,  // Запланирован
        Departed,   // Вылетел
        Arrived,    // Прибыл
        Cancelled,  // Отменен
        Delayed     // Задержан
    }

    class Airport
    {
        private string code;        // Код аэропорта (например, SVO, JFK)
        private string name;        // Полное название
        private string city;        // Город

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
        private DateTime scheduledDeparture;
        private DateTime scheduledArrival;
        private FlightStatus status;

        public Flight(string flightNumber, Airport departure, Airport arrival,
                      DateTime scheduledDeparture, DateTime scheduledArrival)
        {
            this.flightNumber = flightNumber;
            this.departureAirport = departure;
            this.arrivalAirport = arrival;
            this.scheduledDeparture = scheduledDeparture;
            this.scheduledArrival = scheduledArrival;
            this.status = FlightStatus.Scheduled;
        }

        public string FlightNumber { get { return flightNumber; } }
        public Airport DepartureAirport { get { return departureAirport; } }
        public Airport ArrivalAirport { get { return arrivalAirport; } }
        public DateTime ScheduledDeparture { get { return scheduledDeparture; } }
        public DateTime ScheduledArrival { get { return scheduledArrival; } }
        public FlightStatus Status { get { return status; } set { status = value; } }

        public string GetStatusString()
        {
            switch (status)
            {
                case FlightStatus.Scheduled: return "Запланирован";
                case FlightStatus.Departed: return "Вылетел";
                case FlightStatus.Arrived: return "Прибыл";
                case FlightStatus.Cancelled: return "Отменен";
                case FlightStatus.Delayed: return "Задержан";
                default: return "Неизвестно";
            }
        }

        public void ShowInfo()
        {
            Console.WriteLine($"\nРейс {flightNumber}:");
            Console.WriteLine($"  Отправление: {departureAirport.Code} ({departureAirport.City})");
            Console.WriteLine($"  Назначение: {arrivalAirport.Code} ({arrivalAirport.City})");
            Console.WriteLine($"  Время вылета (план): {scheduledDeparture:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"  Время прилета (план): {scheduledArrival:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"  Статус: {GetStatusString()}");
        }
    }

    class Departure
    {
        private Flight flight;
        private DateTime actualDepartureTime;
        private string gate;            // Выход на посадку

        public Departure(Flight flight, DateTime actualDepartureTime, string gate)
        {
            this.flight = flight;
            this.actualDepartureTime = actualDepartureTime;
            this.gate = gate;
            flight.Status = FlightStatus.Departed;
        }

        public Flight Flight { get { return flight; } }
        public DateTime ActualDepartureTime { get { return actualDepartureTime; } }
        public string Gate { get { return gate; } }

        public void ShowInfo()
        {
            Console.WriteLine($"\n=== Отправление ===");
            Console.WriteLine($"Рейс: {flight.FlightNumber}");
            Console.WriteLine($"Фактическое время вылета: {actualDepartureTime:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Выход: {gate}");
        }
    }

    class Arrival
    {
        private Flight flight;
        private DateTime actualArrivalTime;
        private string baggageClaim; 

        public Arrival(Flight flight, DateTime actualArrivalTime, string baggageClaim)
        {
            this.flight = flight;
            this.actualArrivalTime = actualArrivalTime;
            this.baggageClaim = baggageClaim;
            flight.Status = FlightStatus.Arrived;
        }

        public Flight Flight { get { return flight; } }
        public DateTime ActualArrivalTime { get { return actualArrivalTime; } }
        public string BaggageClaim { get { return baggageClaim; } }

        public void ShowInfo()
        {
            Console.WriteLine($"\n=== Прибытие ===");
            Console.WriteLine($"Рейс: {flight.FlightNumber}");
            Console.WriteLine($"Фактическое время прилета: {actualArrivalTime:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Зона выдачи багажа: {baggageClaim}");
        }
    }

    class AirportSystem
    {
        static Dictionary<string, Airport> airports;        // Аэропорты по коду
        static Dictionary<string, Flight> flights;          // Рейсы по номеру
        static List<Departure> departures;                  // Зарегистрированные отправления
        static List<Arrival> arrivals;                      // Зарегистрированные прибытия

        static AirportSystem()
        {
            airports = new Dictionary<string, Airport>();
            flights = new Dictionary<string, Flight>();
            departures = new List<Departure>();
            arrivals = new List<Arrival>();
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
                              DateTime scheduledDeparture, DateTime scheduledArrival)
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
            if (scheduledArrival <= scheduledDeparture)
            {
                Console.WriteLine("Время прибытия должно быть позже времени отправления.");
                return;
            }

            Airport dep = airports[departureCode.ToUpper()];
            Airport arr = airports[arrivalCode.ToUpper()];
            Flight f = new Flight(flightNumber, dep, arr, scheduledDeparture, scheduledArrival);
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
            
            AddFlight(number, depCode, arrCode, depTime, arrTime);
        }

        static void RegisterDeparture(string flightNumber, DateTime actualTime, string gate)
        {
            if (!flights.ContainsKey(flightNumber))
            {
                Console.WriteLine($"Рейс {flightNumber} не найден.");
                return;
            }

            Flight flight = flights[flightNumber];
            
            if (flight.Status == FlightStatus.Arrived)
            {
                Console.WriteLine($"Рейс {flightNumber} уже прибыл. Нельзя зарегистрировать отправление.");
                return;
            }
            
            if (flight.Status == FlightStatus.Departed)
            {
                Console.WriteLine($"Рейс {flightNumber} уже вылетел.");
                return;
            }

            Departure dep = new Departure(flight, actualTime, gate);
            departures.Add(dep);
            Console.WriteLine($"Отправление рейса {flightNumber} зарегистрировано.");
        }

        static void RegisterDepartureInteractive()
        {
            Console.Write("Введите номер рейса: ");
            string number = Console.ReadLine();
            Console.Write("Введите фактическое время вылета (ГГГГ-ММ-ДД ЧЧ:ММ): ");
            DateTime time = DateTime.Parse(Console.ReadLine());
            Console.Write("Введите номер выхода (gate): ");
            string gate = Console.ReadLine();
            RegisterDeparture(number, time, gate);
        }

        static void RegisterArrival(string flightNumber, DateTime actualTime, string baggageClaim)
        {
            if (!flights.ContainsKey(flightNumber))
            {
                Console.WriteLine($"Рейс {flightNumber} не найден.");
                return;
            }

            Flight flight = flights[flightNumber];
            
            if (flight.Status == FlightStatus.Arrived)
            {
                Console.WriteLine($"Рейс {flightNumber} уже прибыл.");
                return;
            }
            
            if (flight.Status != FlightStatus.Departed && flight.Status != FlightStatus.Scheduled)
            {
                Console.WriteLine($"Рейс {flightNumber} не может быть зарегистрирован как прибывший (статус: {flight.GetStatusString()}).");
                return;
            }

            Arrival arr = new Arrival(flight, actualTime, baggageClaim);
            arrivals.Add(arr);
            Console.WriteLine($"Прибытие рейса {flightNumber} зарегистрировано.");
        }

        static void RegisterArrivalInteractive()
        {
            Console.Write("Введите номер рейса: ");
            string number = Console.ReadLine();
            Console.Write("Введите фактическое время прилета (ГГГГ-ММ-ДД ЧЧ:ММ): ");
            DateTime time = DateTime.Parse(Console.ReadLine());
            Console.Write("Введите зону выдачи багажа: ");
            string baggage = Console.ReadLine();
            RegisterArrival(number, time, baggage);
        }

        static void ChangeFlightStatus(string flightNumber, FlightStatus newStatus)
        {
            if (!flights.ContainsKey(flightNumber))
            {
                Console.WriteLine($"Рейс {flightNumber} не найден.");
                return;
            }

            Flight flight = flights[flightNumber];
            string oldStatus = flight.GetStatusString();
            flight.Status = newStatus;
            Console.WriteLine($"Статус рейса {flightNumber} изменен с \"{oldStatus}\" на \"{flight.GetStatusString()}\".");
        }

        static void ChangeFlightStatusInteractive()
        {
            Console.Write("Введите номер рейса: ");
            string number = Console.ReadLine();
            Console.WriteLine("Выберите новый статус:");
            Console.WriteLine("1 - Запланирован");
            Console.WriteLine("2 - Вылетел");
            Console.WriteLine("3 - Прибыл");
            Console.WriteLine("4 - Отменен");
            Console.WriteLine("5 - Задержан");
            Console.Write("Ваш выбор: ");
            int choice = int.Parse(Console.ReadLine());
            
            FlightStatus status = FlightStatus.Scheduled;
            switch (choice)
            {
                case 1: status = FlightStatus.Scheduled; break;
                case 2: status = FlightStatus.Departed; break;
                case 3: status = FlightStatus.Arrived; break;
                case 4: status = FlightStatus.Cancelled; break;
                case 5: status = FlightStatus.Delayed; break;
                default: Console.WriteLine("Неверный выбор."); return;
            }
            ChangeFlightStatus(number, status);
        }

        static void ShowDepartedNotArrived()
        {
            Console.WriteLine("\n=== ВЫЛЕТЕВШИЕ, НО НЕ ПРИБЫВШИЕ РЕЙСЫ ===");
            bool found = false;
            
            foreach (var pair in flights)
            {
                Flight flight = pair.Value;
                if (flight.Status == FlightStatus.Departed)
                {
                    found = true;
                    flight.ShowInfo();

                    foreach (Departure d in departures)
                    {
                        if (d.Flight.FlightNumber == flight.FlightNumber)
                        {
                            Console.WriteLine($"  Фактическое время вылета: {d.ActualDepartureTime:dd.MM.yyyy HH:mm}");
                            Console.WriteLine($"  Выход: {d.Gate}");
                            break;
                        }
                    }
                }
            }
            
            if (!found)
            {
                Console.WriteLine("Нет рейсов, которые вылетели, но еще не прибыли.");
            }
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

        static void ShowDepartures()
        {
            if (departures.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных отправлений.");
                return;
            }
            Console.WriteLine("\n=== ИСТОРИЯ ОТПРАВЛЕНИЙ ===");
            foreach (Departure d in departures)
            {
                d.ShowInfo();
            }
        }

        static void ShowArrivals()
        {
            if (arrivals.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных прибытий.");
                return;
            }
            Console.WriteLine("\n=== ИСТОРИЯ ПРИБЫТИЙ ===");
            foreach (Arrival a in arrivals)
            {
                a.ShowInfo();
            }
        }

        static void ShowFlightInfo(string flightNumber)
        {
            if (!flights.ContainsKey(flightNumber))
            {
                Console.WriteLine($"Рейс {flightNumber} не найден.");
                return;
            }
            flights[flightNumber].ShowInfo();
        }

        static void ShowFlightInfoInteractive()
        {
            Console.Write("Введите номер рейса: ");
            string number = Console.ReadLine();
            ShowFlightInfo(number);
        }

        static void Main()
        {
            AddAirport("SVO", "Шереметьево", "Москва");
            AddAirport("DME", "Домодедово", "Москва");
            AddAirport("LED", "Пулково", "Санкт-Петербург");
            AddAirport("KZN", "Казань", "Казань");
            AddAirport("JFK", "John F. Kennedy", "Нью-Йорк");
            
            AddFlight("SU1234", "SVO", "LED", 
                      DateTime.Today.AddHours(10), DateTime.Today.AddHours(11).AddMinutes(30));
            AddFlight("SU5678", "DME", "KZN", 
                      DateTime.Today.AddHours(14), DateTime.Today.AddHours(16));
            AddFlight("SU9012", "LED", "SVO", 
                      DateTime.Today.AddHours(8), DateTime.Today.AddHours(9).AddMinutes(30));

            RegisterDeparture("SU1234", DateTime.Today.AddHours(10).AddMinutes(5), "A12");
            
            int choice = -1;
            do
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine("║            АЭРОПЕРЕВОЗКИ                       ║");
                Console.WriteLine("╠════════════════════════════════════════════════╣");
                Console.WriteLine("║  1 - Добавить аэропорт                         ║");
                Console.WriteLine("║  2 - Добавить рейс                             ║");
                Console.WriteLine("║  3 - Зарегистрировать отправление (вылет)      ║");
                Console.WriteLine("║  4 - Зарегистрировать прибытие                 ║");
                Console.WriteLine("║  5 - Изменить статус рейса                     ║");
                Console.WriteLine("║  6 - Показать вылетевшие, но не прибывшие рейсы║");
                Console.WriteLine("║  7 - Показать все рейсы                        ║");
                Console.WriteLine("║  8 - Показать все аэропорты                    ║");
                Console.WriteLine("║  9 - Показать историю отправлений              ║");
                Console.WriteLine("║ 10 - Показать историю прибытий                 ║");
                Console.WriteLine("║ 11 - Информация о рейсе                        ║");
                Console.WriteLine("║  0 - Выйти                                     ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.Write("Ваш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1: AddAirportInteractive(); break;
                    case 2: AddFlightInteractive(); break;
                    case 3: RegisterDepartureInteractive(); break;
                    case 4: RegisterArrivalInteractive(); break;
                    case 5: ChangeFlightStatusInteractive(); break;
                    case 6: ShowDepartedNotArrived(); break;
                    case 7: ShowAllFlights(); break;
                    case 8: ShowAllAirports(); break;
                    case 9: ShowDepartures(); break;
                    case 10: ShowArrivals(); break;
                    case 11: ShowFlightInfoInteractive(); break;
                    case 0: Console.WriteLine("Выход из программы. До свидания!"); break;
                    default: Console.WriteLine("Неверный выбор. Попробуйте снова."); break;
                }
            } while (choice != 0);
        }
    }
}