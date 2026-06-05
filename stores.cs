using System;
using System.Collections.Generic;

using System;
using System.Collections.Generic;

// 5.2. Склады
// Сущности: Товары (Goods), Склады (Warehouses), Поставки (Deliveries), Отгрузки (Shipments)
// Функции: Добавление сущностей, приход/расход товаров, остатки на складах

namespace WarehouseApp
{
    enum Unit { kg, pcs, liters, meters }

    class Goods
    {
        private string name;
        private Unit unit;

        public Goods(string name, Unit unit)
        {
            this.name = name;
            this.unit = unit;
        }

        public string Name { get { return name; } }
        public Unit Unit { get { return unit; } }

        public override string ToString()
        {
            string unitStr = "";
            switch (unit)
            {
                case Unit.kg: unitStr = "кг"; break;
                case Unit.pcs: unitStr = "шт"; break;
                case Unit.liters: unitStr = "л"; break;
                case Unit.meters: unitStr = "м"; break;
            }
            return $"{name} ({unitStr})";
        }
    }

    class Warehouse
    {
        private string name;
        private string address;
        private Dictionary<Goods, decimal> stocks; // Товары и их количество

        public Warehouse(string name, string address)
        {
            this.name = name;
            this.address = address;
            this.stocks = new Dictionary<Goods, decimal>();
        }

        public string Name { get { return name; } }
        public string Address { get { return address; } }

        public bool AddGoods(Goods goods, decimal quantity)
        {
            if (quantity <= 0) return false;

            if (stocks.ContainsKey(goods))
                stocks[goods] += quantity;
            else
                stocks.Add(goods, quantity);
            return true;
        }

        public bool RemoveGoods(Goods goods, decimal quantity)
        {
            if (quantity <= 0) return false;

            if (!stocks.ContainsKey(goods) || stocks[goods] < quantity)
                return false;

            stocks[goods] -= quantity;
            if (stocks[goods] == 0)
                stocks.Remove(goods);
            return true;
        }

        public decimal GetStock(Goods goods)
        {
            if (stocks.ContainsKey(goods))
                return stocks[goods];
            return 0;
        }

        public void ShowStocks()
        {
            if (stocks.Count == 0)
            {
                Console.WriteLine($"Склад \"{name}\" пуст.");
                return;
            }

            Console.WriteLine($"\n=== Склад \"{name}\" ({address}) ===");
            foreach (var pair in stocks)
            {
                string unitStr = "";
                switch (pair.Key.Unit)
                {
                    case Unit.kg: unitStr = "кг"; break;
                    case Unit.pcs: unitStr = "шт"; break;
                    case Unit.liters: unitStr = "л"; break;
                    case Unit.meters: unitStr = "м"; break;
                }
                Console.WriteLine($"  {pair.Key.Name}: {pair.Value} {unitStr}");
            }
        }
    }

    class Delivery
    {
        private DateTime date;
        private Goods goods;
        private decimal quantity;
        private Warehouse warehouse;

        public Delivery(DateTime date, Goods goods, decimal quantity, Warehouse warehouse)
        {
            this.date = date;
            this.goods = goods;
            this.quantity = quantity;
            this.warehouse = warehouse;
        }

        public void Execute()
        {
            if (warehouse.AddGoods(goods, quantity))
                Console.WriteLine($"Поставка: {goods.Name} в кол-ве {quantity} поступила на склад \"{warehouse.Name}\"");
            else
                Console.WriteLine("Ошибка при выполнении поставки");
        }

        public DateTime Date { get { return date; } }
    }

    class Shipment
    {
        private DateTime date;
        private Goods goods;
        private decimal quantity;
        private Warehouse warehouse;

        public Shipment(DateTime date, Goods goods, decimal quantity, Warehouse warehouse)
        {
            this.date = date;
            this.goods = goods;
            this.quantity = quantity;
            this.warehouse = warehouse;
        }

        public void Execute()
        {
            if (warehouse.RemoveGoods(goods, quantity))
                Console.WriteLine($"Отгрузка: {goods.Name} в кол-ве {quantity} отгружена со склада \"{warehouse.Name}\"");
            else
                Console.WriteLine($"Ошибка: недостаточно товара {goods.Name} на складе \"{warehouse.Name}\"");
        }

        public DateTime Date { get { return date; } }
    }

    class WarehouseSystem
    {
        static Dictionary<string, Goods> goodsCatalog;      
        static Dictionary<string, Warehouse> warehouses;  
        static List<Delivery> deliveries;                   
        static List<Shipment> shipments;                    

        static WarehouseSystem()
        {
            goodsCatalog = new Dictionary<string, Goods>();
            warehouses = new Dictionary<string, Warehouse>();
            deliveries = new List<Delivery>();
            shipments = new List<Shipment>();
        }

        static void AddGoods(string name, Unit unit)
        {
            if (!goodsCatalog.ContainsKey(name))
            {
                Goods g = new Goods(name, unit);
                goodsCatalog.Add(name, g);
                Console.WriteLine($"Товар \"{name}\" добавлен в каталог.");
            }
            else
            {
                Console.WriteLine($"Товар \"{name}\" уже существует.");
            }
        }

        static void AddGoodsInteractive()
        {
            Console.Write("Введите наименование товара: ");
            string name = Console.ReadLine();
            Console.WriteLine("Выберите единицу измерения:");
            Console.WriteLine("1 - кг");
            Console.WriteLine("2 - штуки");
            Console.WriteLine("3 - литры");
            Console.WriteLine("4 - метры");
            Console.Write("Ваш выбор: ");
            int choice = int.Parse(Console.ReadLine());
            
            Unit unit = Unit.kg;
            switch (choice)
            {
                case 1: unit = Unit.kg; break;
                case 2: unit = Unit.pcs; break;
                case 3: unit = Unit.liters; break;
                case 4: unit = Unit.meters; break;
                default: Console.WriteLine("Выбрано значение по умолчанию (кг)"); break;
            }
            AddGoods(name, unit);
        }

        static void AddWarehouse(string name, string address)
        {
            if (!warehouses.ContainsKey(name))
            {
                Warehouse w = new Warehouse(name, address);
                warehouses.Add(name, w);
                Console.WriteLine($"Склад \"{name}\" добавлен.");
            }
            else
            {
                Console.WriteLine($"Склад \"{name}\" уже существует.");
            }
        }

        static void AddWarehouseInteractive()
        {
            Console.Write("Введите название склада: ");
            string name = Console.ReadLine();
            Console.Write("Введите адрес склада: ");
            string address = Console.ReadLine();
            AddWarehouse(name, address);
        }

        static void CreateDelivery(DateTime date, string goodsName, decimal quantity, string warehouseName)
        {
            if (!goodsCatalog.ContainsKey(goodsName))
            {
                Console.WriteLine($"Товар \"{goodsName}\" не найден в каталоге.");
                return;
            }
            if (!warehouses.ContainsKey(warehouseName))
            {
                Console.WriteLine($"Склад \"{warehouseName}\" не найден.");
                return;
            }

            Goods goods = goodsCatalog[goodsName];
            Warehouse warehouse = warehouses[warehouseName];
            Delivery delivery = new Delivery(date, goods, quantity, warehouse);
            delivery.Execute();
            deliveries.Add(delivery);
        }

        static void CreateDeliveryInteractive()
        {
            Console.Write("Введите название товара: ");
            string goods = Console.ReadLine();
            Console.Write("Введите количество: ");
            decimal quantity = decimal.Parse(Console.ReadLine());
            Console.Write("Введите название склада: ");
            string warehouse = Console.ReadLine();
            CreateDelivery(DateTime.Today, goods, quantity, warehouse);
        }

        static void CreateShipment(DateTime date, string goodsName, decimal quantity, string warehouseName)
        {
            if (!goodsCatalog.ContainsKey(goodsName))
            {
                Console.WriteLine($"Товар \"{goodsName}\" не найден в каталоге.");
                return;
            }
            if (!warehouses.ContainsKey(warehouseName))
            {
                Console.WriteLine($"Склад \"{warehouseName}\" не найден.");
                return;
            }

            Goods goods = goodsCatalog[goodsName];
            Warehouse warehouse = warehouses[warehouseName];
            Shipment shipment = new Shipment(date, goods, quantity, warehouse);
            shipment.Execute();
            shipments.Add(shipment);
        }

        static void CreateShipmentInteractive()
        {
            Console.Write("Введите название товара: ");
            string goods = Console.ReadLine();
            Console.Write("Введите количество: ");
            decimal quantity = decimal.Parse(Console.ReadLine());
            Console.Write("Введите название склада: ");
            string warehouse = Console.ReadLine();
            CreateShipment(DateTime.Today, goods, quantity, warehouse);
        }

        static void ShowWarehouseStocks(string warehouseName)
        {
            if (!warehouses.ContainsKey(warehouseName))
            {
                Console.WriteLine($"Склад \"{warehouseName}\" не найден.");
                return;
            }
            warehouses[warehouseName].ShowStocks();
        }

        static void ShowWarehouseStocksInteractive()
        {
            Console.Write("Введите название склада: ");
            string name = Console.ReadLine();
            ShowWarehouseStocks(name);
        }

        static void ShowAllWarehouses()
        {
            if (warehouses.Count == 0)
            {
                Console.WriteLine("Нет зарегистрированных складов.");
                return;
            }
            Console.WriteLine("\n=== Список складов ===");
            foreach (var pair in warehouses)
            {
                Console.WriteLine($"{pair.Key} - {pair.Value.Address}");
            }
        }

        static void ShowGoodsCatalog()
        {
            if (goodsCatalog.Count == 0)
            {
                Console.WriteLine("Каталог товаров пуст.");
                return;
            }
            Console.WriteLine("\n=== Каталог товаров ===");
            foreach (var pair in goodsCatalog)
            {
                Console.WriteLine($"  {pair.Value.ToString()}");
            }
        }

        static void ShowGoodsStocks(string goodsName)
        {
            if (!goodsCatalog.ContainsKey(goodsName))
            {
                Console.WriteLine($"Товар \"{goodsName}\" не найден в каталоге.");
                return;
            }

            Goods goods = goodsCatalog[goodsName];
            Console.WriteLine($"\n=== Остатки товара \"{goodsName}\" по складам ===");
            bool found = false;
            foreach (var pair in warehouses)
            {
                decimal stock = pair.Value.GetStock(goods);
                if (stock > 0)
                {
                    found = true;
                    string unitStr = "";
                    switch (goods.Unit)
                    {
                        case Unit.kg: unitStr = "кг"; break;
                        case Unit.pcs: unitStr = "шт"; break;
                        case Unit.liters: unitStr = "л"; break;
                        case Unit.meters: unitStr = "м"; break;
                    }
                    Console.WriteLine($"  {pair.Key}: {stock} {unitStr}");
                }
            }
            if (!found)
                Console.WriteLine($"  Товар \"{goodsName}\" отсутствует на всех складах.");
        }

        static void ShowGoodsStocksInteractive()
        {
            Console.Write("Введите название товара: ");
            string name = Console.ReadLine();
            ShowGoodsStocks(name);
        }

        static void Main()
        {
            AddGoods("Мука", Unit.kg);
            AddGoods("Сахар", Unit.kg);
            AddGoods("Молоко", Unit.liters);
            AddGoods("Стулья", Unit.pcs);
            
            AddWarehouse("Основной", "ул. Ленина, 1");
            AddWarehouse("Резервный", "ул. Промышленная, 15");
            
            CreateDelivery(DateTime.Today.AddDays(-5), "Мука", 500, "Основной");
            CreateDelivery(DateTime.Today.AddDays(-3), "Сахар", 300, "Основной");
            CreateDelivery(DateTime.Today.AddDays(-2), "Молоко", 1000, "Резервный");
            CreateDelivery(DateTime.Today.AddDays(-1), "Стулья", 50, "Основной");

            int choice = -1;
            do
            {
                Console.WriteLine("\n╔════════════════════════════════════════════╗");
                Console.WriteLine("║           СКЛАДСКАЯ СИСТЕМА                ║");
                Console.WriteLine("╠════════════════════════════════════════════╣");
                Console.WriteLine("║  1 - Добавить товар в каталог             ║");
                Console.WriteLine("║  2 - Добавить склад                        ║");
                Console.WriteLine("║  3 - Приход товара (поставка)              ║");
                Console.WriteLine("║  4 - Расход товара (отгрузка)              ║");
                Console.WriteLine("║  5 - Показать остатки на складе            ║");
                Console.WriteLine("║  6 - Показать все склады                   ║");
                Console.WriteLine("║  7 - Показать каталог товаров              ║");
                Console.WriteLine("║  8 - Показать остатки товара по складам    ║");
                Console.WriteLine("║  0 - Выйти                                 ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.Write("Ваш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1: AddGoodsInteractive(); break;
                    case 2: AddWarehouseInteractive(); break;
                    case 3: CreateDeliveryInteractive(); break;
                    case 4: CreateShipmentInteractive(); break;
                    case 5: ShowWarehouseStocksInteractive(); break;
                    case 6: ShowAllWarehouses(); break;
                    case 7: ShowGoodsCatalog(); break;
                    case 8: ShowGoodsStocksInteractive(); break;
                    case 0: Console.WriteLine("Выход из программы. До свидания!"); break;
                    default: Console.WriteLine("Неверный выбор. Попробуйте снова."); break;
                }
            } while (choice != 0);
        }
    }
}