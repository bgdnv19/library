using System;
using System.Collections.Generic;

// 5.7. Компьютерная сеть
// Сущности: Компьютеры (Computers), Комнаты (Rooms),
//          Комплектующие компьютеров (Accessories), Типы комплектующих (Types)
// Функции: Добавление и редактирование сущностей,
//          вывод индивидуальных характеристик каждого компьютера,
//          вывод суммарных характеристик всех компьютеров

namespace ComputerNetworkApp
{
    enum AccessoryType
    {
        Processor,      
        RAM,            // Оперативная память
        HDD,            // Жесткий диск
        SSD,            // Твердотельный накопитель
        Motherboard,    // Материнская плата
        PowerSupply,    // Блок питания
        GPU,            // Видеокарта
        Monitor,        // Монитор
        Keyboard,       // Клавиатура
        Mouse           // Мышь
    }

    class ComponentType
    {
        private AccessoryType type;
        private string name;
        private string unit;        // Единица измерения (ГГц, ГБ, шт и т.д.)

        public ComponentType(AccessoryType type, string name, string unit)
        {
            this.type = type;
            this.name = name;
            this.unit = unit;
        }

        public AccessoryType Type { get { return type; } }
        public string Name { get { return name; } }
        public string Unit { get { return unit; } }

        public override string ToString()
        {
            return name;
        }
    }

    class Accessory
    {
        private string model;
        private ComponentType type;
        private string manufacturer;
        private string specification;   // Характеристики 
        private decimal price;

        public Accessory(string model, ComponentType type, string manufacturer, 
                         string specification, decimal price)
        {
            this.model = model;
            this.type = type;
            this.manufacturer = manufacturer;
            this.specification = specification;
            this.price = price;
        }

        public string Model { get { return model; } }
        public ComponentType Type { get { return type; } }
        public string Manufacturer { get { return manufacturer; } }
        public string Specification { get { return specification; } }
        public decimal Price { get { return price; } }

        public void ShowInfo()
        {
            Console.WriteLine($"    {type.Name}: {manufacturer} {model} ({specification})");
        }
    }

    class Room
    {
        private int roomNumber;
        private string building;
        private string department;

        public Room(int roomNumber, string building, string department)
        {
            this.roomNumber = roomNumber;
            this.building = building;
            this.department = department;
        }

        public int RoomNumber { get { return roomNumber; } }
        public string Building { get { return building; } }
        public string Department { get { return department; } }

        public override string ToString()
        {
            return $"Комната {roomNumber} (корпус {building}, {department})";
        }
    }

    class Computer
    {
        private string inventoryNumber;     // Инвентарный номер
        private string name;                // Название ПК
        private Room room;                  // Комната
        private List<Accessory> accessories; // Комплектующие

        public Computer(string inventoryNumber, string name, Room room)
        {
            this.inventoryNumber = inventoryNumber;
            this.name = name;
            this.room = room;
            this.accessories = new List<Accessory>();
        }

        public string InventoryNumber { get { return inventoryNumber; } }
        public string Name { get { return name; } }
        public Room Room { get { return room; } }
        public List<Accessory> Accessories { get { return accessories; } }

        public void AddAccessory(Accessory accessory)
        {
            accessories.Add(accessory);
        }

        public bool RemoveAccessory(string model)
        {
            Accessory toRemove = accessories.Find(a => a.Model == model);
            if (toRemove != null)
            {
                accessories.Remove(toRemove);
                return true;
            }
            return false;
        }

        public string GetTotalSpecification(AccessoryType type)
        {
            decimal totalValue = 0;
            string unit = "";
            int count = 0;

            foreach (Accessory a in accessories)
            {
                if (a.Type.Type == type)
                {
                    count++;
                    string spec = a.Specification;
                    string numStr = "";
                    foreach (char c in spec)
                    {
                        if (char.IsDigit(c) || c == '.' || c == ',')
                            numStr += c;
                        else
                            break;
                    }
                    if (numStr.Length > 0)
                    {
                        numStr = numStr.Replace('.', ',');
                        if (decimal.TryParse(numStr, out decimal val))
                        {
                            totalValue += val;
                            unit = a.Type.Unit;
                        }
                    }
                }
            }

            if (count == 0)
                return "не установлено";
            
            if (type == AccessoryType.RAM || type == AccessoryType.HDD || type == AccessoryType.SSD)
                return $"{totalValue} {unit} (всего)";
            else if (type == AccessoryType.Processor)
                return $"{totalValue} {unit} (суммарная частота)";
            else
                return $"{totalValue} {unit}";
        }

        public void ShowIndividualCharacteristics()
        {
            Console.WriteLine($"\n╔════════════════════════════════════════════════╗");
            Console.WriteLine($"║  Компьютер: {name} (инв. №{inventoryNumber})");
            Console.WriteLine($"╠════════════════════════════════════════════════╣");
            Console.WriteLine($"║  Расположение: {room}");
            Console.WriteLine($"╠════════════════════════════════════════════════╣");
            Console.WriteLine($"║  КОМПЛЕКТУЮЩИЕ:");
            
            if (accessories.Count == 0)
            {
                Console.WriteLine($"║    Нет комплектующих");
            }
            else
            {
                foreach (Accessory a in accessories)
                {
                    string line = $"    {a.Type.Name}: {a.Manufacturer} {a.Model} ({a.Specification})";
                    Console.WriteLine($"║  {line,-48}║");
                }
            }
            Console.WriteLine($"╚════════════════════════════════════════════════╝");
        }

        public void ShowShortInfo()
        {
            Console.WriteLine($"{inventoryNumber} | {name} | {room}");
        }
    }

    class ComputerNetwork
    {
        static Dictionary<AccessoryType, ComponentType> componentTypes;  // Типы комплектующих
        static Dictionary<string, Accessory> accessories;                 // Комплектующие по модели
        static Dictionary<int, Room> rooms;                               // Комнаты по номеру
        static Dictionary<string, Computer> computers;                    // Компьютеры по инв. номеру

        static ComputerNetwork()
        {
            componentTypes = new Dictionary<AccessoryType, ComponentType>();
            accessories = new Dictionary<string, Accessory>();
            rooms = new Dictionary<int, Room>();
            computers = new Dictionary<string, Computer>();

            InitializeComponentTypes();
        }

        static void InitializeComponentTypes()
        {
            AddComponentType(AccessoryType.Processor, "Процессор", "ГГц");
            AddComponentType(AccessoryType.RAM, "Оперативная память", "ГБ");
            AddComponentType(AccessoryType.HDD, "Жесткий диск", "ГБ");
            AddComponentType(AccessoryType.SSD, "SSD накопитель", "ГБ");
            AddComponentType(AccessoryType.Motherboard, "Материнская плата", "шт");
            AddComponentType(AccessoryType.PowerSupply, "Блок питания", "Вт");
            AddComponentType(AccessoryType.GPU, "Видеокарта", "ГБ");
            AddComponentType(AccessoryType.Monitor, "Монитор", "дюйм");
            AddComponentType(AccessoryType.Keyboard, "Клавиатура", "шт");
            AddComponentType(AccessoryType.Mouse, "Мышь", "шт");
        }

        static void AddComponentType(AccessoryType type, string name, string unit)
        {
            ComponentType ct = new ComponentType(type, name, unit);
            componentTypes.Add(type, ct);
        }

        static void AddAccessory(string model, AccessoryType type, string manufacturer, 
                                  string specification, decimal price)
        {
            if (!componentTypes.ContainsKey(type))
            {
                Console.WriteLine($"Тип комплектующего не найден.");
                return;
            }
            if (accessories.ContainsKey(model))
            {
                Console.WriteLine($"Комплектующее с моделью {model} уже существует.");
                return;
            }

            ComponentType ct = componentTypes[type];
            Accessory a = new Accessory(model, ct, manufacturer, specification, price);
            accessories.Add(model, a);
            Console.WriteLine($"Комплектующее {manufacturer} {model} ({ct.Name}) добавлено.");
        }

        static AccessoryType InputAccessoryType()
        {
            Console.WriteLine("Выберите тип комплектующего:");
            Console.WriteLine("1  - Процессор");
            Console.WriteLine("2  - Оперативная память");
            Console.WriteLine("3  - Жесткий диск");
            Console.WriteLine("4  - SSD накопитель");
            Console.WriteLine("5  - Материнская плата");
            Console.WriteLine("6  - Блок питания");
            Console.WriteLine("7  - Видеокарта");
            Console.WriteLine("8  - Монитор");
            Console.WriteLine("9  - Клавиатура");
            Console.WriteLine("10 - Мышь");
            Console.Write("Ваш выбор: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: return AccessoryType.Processor;
                case 2: return AccessoryType.RAM;
                case 3: return AccessoryType.HDD;
                case 4: return AccessoryType.SSD;
                case 5: return AccessoryType.Motherboard;
                case 6: return AccessoryType.PowerSupply;
                case 7: return AccessoryType.GPU;
                case 8: return AccessoryType.Monitor;
                case 9: return AccessoryType.Keyboard;
                case 10: return AccessoryType.Mouse;
                default: return AccessoryType.Processor;
            }
        }

        static void AddAccessoryInteractive()
        {
            Console.Write("Введите модель комплектующего: ");
            string model = Console.ReadLine();
            AccessoryType type = InputAccessoryType();
            Console.Write("Введите производителя: ");
            string manufacturer = Console.ReadLine();
            Console.Write("Введите характеристики (например, 3.2 ГГц, 16 ГБ): ");
            string spec = Console.ReadLine();
            Console.Write("Введите цену: ");
            decimal price = decimal.Parse(Console.ReadLine());
            AddAccessory(model, type, manufacturer, spec, price);
        }

        static void AddRoom(int roomNumber, string building, string department)
        {
            if (!rooms.ContainsKey(roomNumber))
            {
                Room r = new Room(roomNumber, building, department);
                rooms.Add(roomNumber, r);
                Console.WriteLine($"Комната {roomNumber} добавлена.");
            }
            else
            {
                Console.WriteLine($"Комната {roomNumber} уже существует.");
            }
        }

        static void AddRoomInteractive()
        {
            Console.Write("Введите номер комнаты: ");
            int number = int.Parse(Console.ReadLine());
            Console.Write("Введите корпус: ");
            string building = Console.ReadLine();
            Console.Write("Введите отдел/кафедру: ");
            string department = Console.ReadLine();
            AddRoom(number, building, department);
        }

        static void AddComputer(string inventoryNumber, string name, int roomNumber)
        {
            if (!rooms.ContainsKey(roomNumber))
            {
                Console.WriteLine($"Комната {roomNumber} не найдена.");
                return;
            }
            if (computers.ContainsKey(inventoryNumber))
            {
                Console.WriteLine($"Компьютер с инв. номером {inventoryNumber} уже существует.");
                return;
            }

            Room room = rooms[roomNumber];
            Computer c = new Computer(inventoryNumber, name, room);
            computers.Add(inventoryNumber, c);
            Console.WriteLine($"Компьютер {name} (инв. №{inventoryNumber}) добавлен.");
        }

        static void AddComputerInteractive()
        {
            Console.Write("Введите инвентарный номер: ");
            string invNumber = Console.ReadLine();
            Console.Write("Введите название компьютера: ");
            string name = Console.ReadLine();
            Console.Write("Введите номер комнаты: ");
            int room = int.Parse(Console.ReadLine());
            AddComputer(invNumber, name, room);
        }

        static void InstallAccessory(string inventoryNumber, string model)
        {
            if (!computers.ContainsKey(inventoryNumber))
            {
                Console.WriteLine($"Компьютер с инв. номером {inventoryNumber} не найден.");
                return;
            }
            if (!accessories.ContainsKey(model))
            {
                Console.WriteLine($"Комплектующее с моделью {model} не найдено.");
                return;
            }

            Computer computer = computers[inventoryNumber];
            Accessory accessory = accessories[model];
            computer.AddAccessory(accessory);
            Console.WriteLine($"Комплектующее {model} установлено в компьютер {computer.Name}.");
        }

        static void InstallAccessoryInteractive()
        {
            Console.Write("Введите инвентарный номер компьютера: ");
            string invNumber = Console.ReadLine();
            Console.Write("Введите модель комплектующего: ");
            string model = Console.ReadLine();
            InstallAccessory(invNumber, model);
        }

        static void ShowComputerCharacteristics(string inventoryNumber)
        {
            if (!computers.ContainsKey(inventoryNumber))
            {
                Console.WriteLine($"Компьютер с инв. номером {inventoryNumber} не найден.");
                return;
            }
            computers[inventoryNumber].ShowIndividualCharacteristics();
        }

        static void ShowComputerCharacteristicsInteractive()
        {
            Console.Write("Введите инвентарный номер компьютера: ");
            string invNumber = Console.ReadLine();
            ShowComputerCharacteristics(invNumber);
        }

        static void ShowTotalCharacteristics()
        {
            if (computers.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных компьютеров.");
                return;
            }

            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║        СУММАРНЫЕ ХАРАКТЕРИСТИКИ                 ║");
            Console.WriteLine("╠════════════════════════════════════════════════╣");

            Dictionary<AccessoryType, int> totalCount = new Dictionary<AccessoryType, int>();
            Dictionary<AccessoryType, decimal> totalRAM = new Dictionary<AccessoryType, decimal>();
            Dictionary<AccessoryType, decimal> totalStorage = new Dictionary<AccessoryType, decimal>();
            
            foreach (AccessoryType type in Enum.GetValues(typeof(AccessoryType)))
            {
                totalCount[type] = 0;
                totalRAM[type] = 0;
                totalStorage[type] = 0;
            }
            
            decimal totalCost = 0;
            int totalComputers = computers.Count;
            int totalProcessors = 0;
            decimal totalProcessorFreq = 0;
            long totalRAMGB = 0;
            long totalStorageGB = 0;

            foreach (Computer computer in computers.Values)
            {
                foreach (Accessory acc in computer.Accessories)
                {
                    totalCount[acc.Type.Type]++;
                    totalCost += acc.Price;

                    string spec = acc.Specification;
                    string numStr = "";
                    foreach (char c in spec)
                    {
                        if (char.IsDigit(c) || c == '.' || c == ',')
                            numStr += c;
                        else
                            break;
                    }
                    if (numStr.Length > 0)
                    {
                        numStr = numStr.Replace('.', ',');
                        if (decimal.TryParse(numStr, out decimal val))
                        {
                            if (acc.Type.Type == AccessoryType.Processor)
                            {
                                totalProcessors++;
                                totalProcessorFreq += val;
                            }
                            else if (acc.Type.Type == AccessoryType.RAM)
                            {
                                totalRAMGB += (long)val;
                            }
                            else if (acc.Type.Type == AccessoryType.HDD || acc.Type.Type == AccessoryType.SSD)
                            {
                                totalStorageGB += (long)val;
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"║  Всего компьютеров: {totalComputers}");
            Console.WriteLine($"║  Общая стоимость оборудования: {totalCost:C}");
            Console.WriteLine($"╠════════════════════════════════════════════════╣");
            Console.WriteLine($"║  СУММАРНЫЕ ХАРАКТЕРИСТИКИ:");
            Console.WriteLine($"║    Всего процессоров: {totalProcessors}");
            if (totalProcessors > 0)
                Console.WriteLine($"║    Суммарная частота CPU: {totalProcessorFreq:F2} ГГц");
            Console.WriteLine($"║    Общий объем ОЗУ: {totalRAMGB} ГБ");
            Console.WriteLine($"║    Общий объем дискового пространства: {totalStorageGB} ГБ");
            
            Console.WriteLine($"╠════════════════════════════════════════════════╣");
            Console.WriteLine($"║  КОЛИЧЕСТВО КОМПЛЕКТУЮЩИХ ПО ТИПАМ:");
            foreach (var pair in totalCount)
            {
                if (pair.Value > 0 && componentTypes.ContainsKey(pair.Key))
                {
                    string line = $"    {componentTypes[pair.Key].Name}: {pair.Value} шт.";
                    Console.WriteLine($"║  {line,-48}║");
                }
            }
            Console.WriteLine($"╚════════════════════════════════════════════════╝");
        }

        static void ShowAllComputers()
        {
            if (computers.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных компьютеров.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ КОМПЬЮТЕРЫ ===");
            foreach (Computer c in computers.Values)
            {
                c.ShowShortInfo();
            }
        }

        static void ShowAllRooms()
        {
            if (rooms.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных комнат.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ КОМНАТЫ ===");
            foreach (Room r in rooms.Values)
            {
                Console.WriteLine($"  {r.ToString()}");
            }
        }

        static void ShowAllAccessories()
        {
            if (accessories.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных комплектующих.");
                return;
            }
            Console.WriteLine("\n=== ВСЕ КОМПЛЕКТУЮЩИЕ ===");
            foreach (Accessory a in accessories.Values)
            {
                Console.WriteLine($"  {a.Manufacturer} {a.Model} - {a.Type.Name}, {a.Specification}, {a.Price:C}");
            }
        }

        static void ShowComputersInRoom(int roomNumber)
        {
            if (!rooms.ContainsKey(roomNumber))
            {
                Console.WriteLine($"Комната {roomNumber} не найдена.");
                return;
            }

            Console.WriteLine($"\n=== КОМПЬЮТЕРЫ В КОМНАТЕ {roomNumber} ===");
            bool found = false;
            foreach (Computer c in computers.Values)
            {
                if (c.Room.RoomNumber == roomNumber)
                {
                    found = true;
                    Console.WriteLine($"  {c.InventoryNumber} | {c.Name}");
                }
            }
            if (!found)
            {
                Console.WriteLine("  В этой комнате нет компьютеров.");
            }
        }

        static void ShowComputersInRoomInteractive()
        {
            Console.Write("Введите номер комнаты: ");
            int number = int.Parse(Console.ReadLine());
            ShowComputersInRoom(number);
        }

        static void Main()
        {
            AddRoom(101, "А", "Кафедра информатики");
            AddRoom(102, "А", "Лаборатория 1");
            AddRoom(201, "Б", "Бухгалтерия");
            
            AddComputer("PC-001", "Учебный ПК-1", 101);
            AddComputer("PC-002", "Учебный ПК-2", 101);
            AddComputer("PC-003", "Сервер", 102);
            AddComputer("PC-004", "Бухгалтерский ПК", 201);
            
            // Добавляем комплектующие
            AddAccessory("Intel i5-12400", AccessoryType.Processor, "Intel", "3.2 ГГц", 18500m);
            AddAccessory("Intel i7-12700", AccessoryType.Processor, "Intel", "3.6 ГГц", 32500m);
            AddAccessory("AMD Ryzen 5", AccessoryType.Processor, "AMD", "3.8 ГГц", 17500m);
            AddAccessory("Kingston 16GB", AccessoryType.RAM, "Kingston", "16 ГБ", 5200m);
            AddAccessory("Kingston 32GB", AccessoryType.RAM, "Kingston", "32 ГБ", 9800m);
            AddAccessory("Samsung 500GB", AccessoryType.SSD, "Samsung", "500 ГБ", 6200m);
            AddAccessory("WD 1TB", AccessoryType.HDD, "Western Digital", "1000 ГБ", 4500m);
            AddAccessory("NVIDIA RTX 3060", AccessoryType.GPU, "NVIDIA", "12 ГБ", 42000m);
            AddAccessory("AOC 24\"", AccessoryType.Monitor, "AOC", "24 дюйма", 12500m);
            AddAccessory("Logitech MK235", AccessoryType.Keyboard, "Logitech", "беспроводная", 3500m);
            AddAccessory("Logitech M185", AccessoryType.Mouse, "Logitech", "беспроводная", 1200m);
            
            InstallAccessory("PC-001", "Intel i5-12400");
            InstallAccessory("PC-001", "Kingston 16GB");
            InstallAccessory("PC-001", "Samsung 500GB");
            InstallAccessory("PC-001", "AOC 24\"");
            InstallAccessory("PC-001", "Logitech MK235");
            InstallAccessory("PC-001", "Logitech M185");
            
            InstallAccessory("PC-002", "AMD Ryzen 5");
            InstallAccessory("PC-002", "Kingston 16GB");
            InstallAccessory("PC-002", "WD 1TB");
            InstallAccessory("PC-002", "AOC 24\"");
            
            InstallAccessory("PC-003", "Intel i7-12700");
            InstallAccessory("PC-003", "Kingston 32GB");
            InstallAccessory("PC-003", "Samsung 500GB");
            InstallAccessory("PC-003", "WD 1TB");
            InstallAccessory("PC-003", "NVIDIA RTX 3060");
            
            InstallAccessory("PC-004", "Intel i5-12400");
            InstallAccessory("PC-004", "Kingston 16GB");
            InstallAccessory("PC-004", "Samsung 500GB");
            InstallAccessory("PC-004", "AOC 24\"");
            InstallAccessory("PC-004", "Logitech MK235");
            InstallAccessory("PC-004", "Logitech M185");

            int choice = -1;
            do
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine("║            КОМПЬЮТЕРНАЯ СЕТЬ                   ║");
                Console.WriteLine("╠════════════════════════════════════════════════╣");
                Console.WriteLine("║  1 - Добавить комнату                          ║");
                Console.WriteLine("║  2 - Добавить компьютер                        ║");
                Console.WriteLine("║  3 - Добавить комплектующее                    ║");
                Console.WriteLine("║  4 - Установить комплектующее в компьютер     ║");
                Console.WriteLine("║  5 - Индивидуальные характеристики компьютера║");
                Console.WriteLine("║  6 - Суммарные характеристики всех компьютеров║");
                Console.WriteLine("║  7 - Показать все компьютеры                  ║");
                Console.WriteLine("║  8 - Показать все комнаты                     ║");
                Console.WriteLine("║  9 - Показать все комплектующие               ║");
                Console.WriteLine("║ 10 - Показать компьютеры в комнате            ║");
                Console.WriteLine("║  0 - Выйти                                    ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.Write("Ваш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1: AddRoomInteractive(); break;
                    case 2: AddComputerInteractive(); break;
                    case 3: AddAccessoryInteractive(); break;
                    case 4: InstallAccessoryInteractive(); break;
                    case 5: ShowComputerCharacteristicsInteractive(); break;
                    case 6: ShowTotalCharacteristics(); break;
                    case 7: ShowAllComputers(); break;
                    case 8: ShowAllRooms(); break;
                    case 9: ShowAllAccessories(); break;
                    case 10: ShowComputersInRoomInteractive(); break;
                    case 0: Console.WriteLine("Выход из программы. До свидания!"); break;
                    default: Console.WriteLine("Неверный выбор. Попробуйте снова."); break;
                }
            } while (choice != 0);
        }
    }
}