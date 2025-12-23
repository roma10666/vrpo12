using System;
using System.Collections.Generic;

namespace RestaurantSystem
{
    // Базовый класс для всех персонажей системы
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }

        public Person(string lastName, string firstName, string middleName)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
        }

        public virtual string GetFullName()
        {
            return $"{LastName} {FirstName} {MiddleName}";
        }
    }

    // Класс клиента ресторана
    public class Client : Person
    {
        public string Phone { get; set; }

        public Client(string lastName, string firstName, string middleName, string phone)
            : base(lastName, firstName, middleName)
        {
            Phone = phone;
        }

        public override string GetFullName()
        {
            return $"{base.GetFullName()} (Телефон: {Phone})";
        }
    }

    // Класс администратора ресторана
    public class Administrator : Person
    {
        public string Position { get; set; }

        public Administrator(string lastName, string firstName, string middleName, string position)
            : base(lastName, firstName, middleName)
        {
            Position = position;
        }

        public string GetInfo()
        {
            return $"{GetFullName()}, Должность: {Position}";
        }
    }

    // Класс блюда в меню
    public class Menu
    {
        public string DishName { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }

        public Menu(string dishName, decimal price, string category)
        {
            DishName = dishName;
            Price = price;
            Category = category;
        }

        public string GetDishInfo()
        {
            return $"{DishName} - {Price} руб. ({Category})";
        }
    }

    // Класс заказа
    public class Order
    {
        public int OrderId { get; set; }
        public Client Client { get; set; }
        public List<Menu> Items { get; set; }
        public string Status { get; set; }

        public Order(int orderId, Client client)
        {
            OrderId = orderId;
            Client = client;
            Items = new List<Menu>();
            Status = "Создан";
        }

        public void AddItem(Menu item)
        {
            Items.Add(item);
            Console.WriteLine($"Блюдо '{item.DishName}' добавлено в заказ №{OrderId}");
        }

        public void RemoveItem(Menu item)
        {
            if (Items.Remove(item))
            {
                Console.WriteLine($"Блюдо '{item.DishName}' удалено из заказа №{OrderId}");
            }
        }

        public decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (var item in Items)
            {
                total += item.Price;
            }
            return total;
        }

        public void Confirm()
        {
            Status = "Подтверждён";
            Console.WriteLine($"Заказ №{OrderId} подтверждён администратором");
        }

        public void Pay()
        {
            Status = "Оплачен";
            Console.WriteLine($"Заказ №{OrderId} оплачен");
        }

        public void DisplayOrderInfo()
        {
            Console.WriteLine($"\n=== Информация о заказе №{OrderId} ===");
            Console.WriteLine($"Клиент: {Client.GetFullName()}");
            Console.WriteLine($"Статус: {Status}");
            Console.WriteLine("Состав заказа:");
			Console.WriteLine("Изменение сделано в ветке dev");
            Console.WriteLine("Изменение сделано в ветке dev");
            foreach (var item in Items)
            {
                Console.WriteLine($"  - {item.GetDishInfo()}");
            }
            Console.WriteLine($"Итого: {CalculateTotal()} руб.");
        }
    }

    // Класс счёта
    public class Bill
    {
        public int BillId { get; set; }
        public Order Order { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; }

        public Bill(int billId, Order order)
        {
            BillId = billId;
            Order = order;
            TotalAmount = Order.CalculateTotal();
            IsPaid = false;
        }

        public void MarkAsPaid()
        {
            IsPaid = true;
            Order.Pay();
            Console.WriteLine($"Счёт №{BillId} отмечен как оплаченный");
        }

        public string GetBillInfo()
        {
            return $"Счёт №{BillId} | Заказ №{Order.OrderId} | Сумма: {TotalAmount} руб. | Оплачен: {(IsPaid ? "Да" : "Нет")}";
        }

        public void DisplayBill()
        {
            Console.WriteLine($"\n=== Счёт №{BillId} ===");
            Console.WriteLine(GetBillInfo());
            Console.WriteLine($"Клиент: {Order.Client.GetFullName()}");
        }
    }

    // Главный класс программы
    class Program
    {
        static List<Menu> menuItems = new List<Menu>();
        static List<Order> orders = new List<Order>();
        static List<Bill> bills = new List<Bill>();
        static List<Client> clients = new List<Client>();
        static List<Administrator> administrators = new List<Administrator>();

        static void Main(string[] args)
        {
            InitializeData(); // Инициализация начальных данных
            int selectedOption = 0;

            while (selectedOption != 12)
            {
                Console.Clear();
                Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ РЕСТОРАНОМ ===\n");

                if (selectedOption == 0)
                {
                    ShowMainMenu();
                    selectedOption = GetUserChoice(1, 12);
                }
                else
                {
                    ProcessMenu(selectedOption);
                    selectedOption = 0;
                }
            }

            Console.WriteLine("\nПрограмма завершена. Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void InitializeData()
        {
            // Добавление начальных данных в меню
            menuItems.Add(new Menu("Салат Цезарь", 450, "Салаты"));
            menuItems.Add(new Menu("Стейк Рибай", 1200, "Горячее"));
            menuItems.Add(new Menu("Тирамису", 350, "Десерты"));
            menuItems.Add(new Menu("Кола", 150, "Напитки"));
            menuItems.Add(new Menu("Пицца Маргарита", 25.50m, "Основное блюдо"));
            menuItems.Add(new Menu("Паста Карбонара", 18.75m, "Основное блюдо"));
            menuItems.Add(new Menu("Апельсиновый сок", 5.20m, "Напитки"));

            // Добавление клиентов
            clients.Add(new Client("Иванов", "Иван", "Иванович", "+7-999-123-45-67"));
            clients.Add(new Client("Петров", "Пётр", "Петрович", "+375291234567"));

            // Добавление администраторов
            administrators.Add(new Administrator("Петров", "Петр", "Петрович", "Старший администратор"));
            administrators.Add(new Administrator("Иванов", "Иван", "Иванович", "Главный администратор"));
        }

        static void ShowMainMenu()
        {
            Console.WriteLine("Главное меню:");
            Console.WriteLine("1. Просмотреть меню");
            Console.WriteLine("2. Создать новый заказ");
            Console.WriteLine("3. Подтвердить заказ");
            Console.WriteLine("4. Оплатить заказ");
            Console.WriteLine("5. Просмотреть все заказы");
            Console.WriteLine("6. Просмотреть все счета");
            Console.WriteLine("7. Просмотреть информацию о заказе (детально)");
            Console.WriteLine("8. Просмотреть информацию о счёте (детально)");
            Console.WriteLine("9. Добавить блюдо в меню");
            Console.WriteLine("10. Добавить клиента");
            Console.WriteLine("11. Добавить администратора");
            Console.WriteLine("12. Выход");
            Console.Write("\nВыберите действие: ");
        }

        static void ProcessMenu(int option)
        {
            switch (option)
            {
                case 1: ViewMenu(); break;
                case 2: CreateOrder(); break;
                case 3: ConfirmOrder(); break;
                case 4: PayOrder(); break;
                case 5: ViewOrders(); break;
                case 6: ViewBills(); break;
                case 7: ViewOrderDetails(); break;
                case 8: ViewBillDetails(); break;
                case 9: AddMenuItem(); break;
                case 10: AddClient(); break;
                case 11: AddAdministrator(); break;
                case 12: return; // Выход
                default: Console.WriteLine("Неверный выбор."); break;
            }

            if (option != 12)
            {
                Console.Write("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void ViewMenu()
        {
            Console.WriteLine("\n--- МЕНЮ РЕСТОРАНА ---");
            if (menuItems.Count == 0)
            {
                Console.WriteLine("Меню пусто.");
                return;
            }

            for (int i = 0; i < menuItems.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {menuItems[i].GetDishInfo()}");
            }
        }

        static void CreateOrder()
        {
            if (clients.Count == 0)
            {
                Console.WriteLine("Нет клиентов. Сначала добавьте клиента.");
                return;
            }

            Console.WriteLine("\n--- СОЗДАНИЕ ЗАКАЗА ---");
            Console.WriteLine("Выберите клиента:");

            for (int i = 0; i < clients.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {clients[i].GetFullName()}");
            }

            int clientIndex = GetUserChoice(1, clients.Count) - 1;
            Client selectedClient = clients[clientIndex];

            Order newOrder = new Order(orders.Count + 1, selectedClient);
            bool addingItems = true;

            while (addingItems)
            {
                ViewMenu();
                Console.WriteLine("\n0. Завершить добавление блюд");
                Console.Write("Выберите блюдо для добавления в заказ: ");

                int dishChoice = GetUserChoice(0, menuItems.Count);
                if (dishChoice == 0)
                {
                    addingItems = false;
                }
                else
                {
                    newOrder.AddItem(menuItems[dishChoice - 1]);
                    Console.WriteLine($"Добавлено: {menuItems[dishChoice - 1].DishName}");
                }
            }

            if (newOrder.Items.Count > 0)
            {
                orders.Add(newOrder);
                Console.WriteLine($"\nЗаказ №{newOrder.OrderId} создан. Сумма: {newOrder.CalculateTotal()} руб.");
                newOrder.DisplayOrderInfo();
            }
            else
            {
                Console.WriteLine("Заказ не создан: не выбрано ни одного блюда.");
            }
        }

        static void ConfirmOrder()
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("Нет заказов для подтверждения.");
                return;
            }

            Console.WriteLine("\n--- ПОДТВЕРЖДЕНИЕ ЗАКАЗА ---");

            // Показываем только не подтверждённые заказы
            var unconfirmedOrders = orders.FindAll(o => o.Status == "Создан");
            if (unconfirmedOrders.Count == 0)
            {
                Console.WriteLine("Нет заказов, ожидающих подтверждения.");
                return;
            }

            Console.WriteLine("Заказы, ожидающие подтверждения:");
            foreach (var Order in unconfirmedOrders)
            {
                Console.WriteLine($"№{Order.OrderId} | Клиент: {Order.Client.GetFullName()} | Сумма: {Order.CalculateTotal()} руб.");
            }

            Console.Write("Введите номер заказа для подтверждения: ");
            int orderId;
            while (!int.TryParse(Console.ReadLine(), out orderId) || !orders.Exists(o => o.OrderId == orderId))
            {
                Console.Write($"Неверный номер заказа. Введите существующий номер: ");
            }

            Order order = orders.Find(o => o.OrderId == orderId);
            if (order != null && order.Status == "Создан")
            {
                // Выбор администратора для подтверждения
                if (administrators.Count == 0)
                {
                    Console.WriteLine("Нет администраторов для подтверждения заказа.");
                    return;
                }

                Console.WriteLine("\nВыберите администратора для подтверждения:");
                for (int i = 0; i < administrators.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {administrators[i].GetInfo()}");
                }

                int adminIndex = GetUserChoice(1, administrators.Count) - 1;
                Administrator admin = administrators[adminIndex];

                order.Confirm();
                Console.WriteLine($"Заказ №{orderId} подтверждён администратором {admin.GetFullName()}");
            }
            else
            {
                Console.WriteLine("Заказ не найден или уже подтверждён.");
            }
        }

        static void PayOrder()
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("Нет заказов для оплаты.");
                return;
            }

            Console.WriteLine("\n--- ОПЛАТА ЗАКАЗА ---");
            var unpaidOrders = orders.FindAll(o => o.Status == "Подтверждён");
            if (unpaidOrders.Count == 0)
            {
                Console.WriteLine("Нет подтверждённых заказов для оплаты.");
                return;
            }

            Console.WriteLine("Подтверждённые заказы для оплаты:");
            foreach (var order in unpaidOrders)
            {
                Console.WriteLine($"Заказ №{order.OrderId} | Клиент: {order.Client.GetFullName()} | Сумма: {order.CalculateTotal()} руб.");
            }

            Console.Write("Введите номер заказа для оплаты: ");
            int orderId;
            while (!int.TryParse(Console.ReadLine(), out orderId) || !orders.Exists(o => o.OrderId == orderId))
            {
                Console.Write($"Неверный номер заказа. Введите существующий номер: ");
            }

            Order orderToPay = orders.Find(o => o.OrderId == orderId);
            if (orderToPay != null && orderToPay.Status == "Подтверждён")
            {
                Bill newBill = new Bill(bills.Count + 1, orderToPay);
                newBill.MarkAsPaid();
                bills.Add(newBill);
                Console.WriteLine($"Счёт №{newBill.BillId} оплачен. Сумма: {newBill.TotalAmount} руб.");
                newBill.DisplayBill();
            }
            else
            {
                Console.WriteLine("Заказ не найден или не готов к оплате.");
            }
        }

        static void ViewOrders()
        {
            Console.WriteLine("\n--- СПИСОК ВСЕХ ЗАКАЗОВ ---");
            if (orders.Count == 0)
            {
                Console.WriteLine("Заказов нет.");
                return;
            }

            foreach (var order in orders)
            {
                Console.WriteLine($"Заказ №{order.OrderId} | Клиент: {order.Client.GetFullName()} | Статус: {order.Status} | Сумма: {order.CalculateTotal()} руб.");
                Console.WriteLine("  Блюда:");
                foreach (var item in order.Items)
                {
                    Console.WriteLine($"    - {item.DishName} ({item.Price} руб.)");
                }
                Console.WriteLine();
            }
        }

        static void ViewBills()
        {
            Console.WriteLine("\n--- СПИСОК СЧЕТОВ ---");
            if (bills.Count == 0)
            {
                Console.WriteLine("Счетов нет.");
                return;
            }

            foreach (var bill in bills)
            {
                Console.WriteLine(bill.GetBillInfo());
            }
        }

        static void ViewOrderDetails()
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("Нет заказов.");
                return;
            }

            Console.WriteLine("\nДоступные заказы:");
            foreach (var Order in orders)
            {
                Console.WriteLine($"№{Order.OrderId} - {Order.Client.GetFullName()} - {Order.Status}");
            }

            Console.Write("Введите номер заказа для просмотра: ");
            int orderId;
            while (!int.TryParse(Console.ReadLine(), out orderId) || !orders.Exists(o => o.OrderId == orderId))
            {
                Console.Write($"Неверный номер заказа. Введите существующий номер: ");
            }

            Order order = orders.Find(o => o.OrderId == orderId);
            if (order != null)
            {
                order.DisplayOrderInfo();
            }
            else
            {
                Console.WriteLine("Заказ не найден.");
            }
        }

        static void ViewBillDetails()
        {
            if (bills.Count == 0)
            {
                Console.WriteLine("Нет счетов.");
                return;
            }

            Console.WriteLine("\nДоступные счета:");
            foreach (var Bill in bills)
            {
                Console.WriteLine($"№{Bill.BillId} - Заказ №{Bill.Order.OrderId} - {Bill.TotalAmount} руб.");
            }

            Console.Write("Введите номер счёта для просмотра: ");
            int billId;
            while (!int.TryParse(Console.ReadLine(), out billId) || !bills.Exists(b => b.BillId == billId))
            {
                Console.Write($"Неверный номер счёта. Введите существующий номер: ");
            }

            Bill bill = bills.Find(b => b.BillId == billId);
            if (bill != null)
            {
                bill.DisplayBill();
            }
            else
            {
                Console.WriteLine("Счёт не найден.");
            }
        }

        static void AddMenuItem()
        {
            Console.WriteLine("\n--- ДОБАВЛЕНИЕ БЛЮДА В МЕНЮ ---");
            Console.Write("Введите название блюда: ");
            string name = Console.ReadLine();

            Console.Write("Введите цену: ");
            decimal price;
            while (!decimal.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.Write("Некорректная цена. Введите положительное число: ");
            }

            Console.Write("Введите категорию: ");
            string category = Console.ReadLine();

            menuItems.Add(new Menu(name, price, category));
            Console.WriteLine($"Блюдо \"{name}\" добавлено в меню.");
        }

        static void AddClient()
        {
            Console.WriteLine("\n--- ДОБАВЛЕНИЕ КЛИЕНТА ---");
            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine();
            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine();
            Console.Write("Введите отчество: ");
            string middleName = Console.ReadLine();
            Console.Write("Введите телефон: ");
            string phone = Console.ReadLine();

            clients.Add(new Client(lastName, firstName, middleName, phone));
            Console.WriteLine($"Клиент {lastName} {firstName} добавлен.");
        }

        static void AddAdministrator()
        {
            Console.WriteLine("\n--- ДОБАВЛЕНИЕ АДМИНИСТРАТОРА ---");
            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine();
            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine();
            Console.Write("Введите отчество: ");
            string middleName = Console.ReadLine();
            Console.Write("Введите должность: ");
            string position = Console.ReadLine();

            administrators.Add(new Administrator(lastName, firstName, middleName, position));
            Console.WriteLine($"Администратор {lastName} {firstName} добавлен.");
        }

        static int GetUserChoice(int min, int max)
        {
            int choice;
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out choice) && choice >= min && choice <= max)
                    return choice;
                Console.Write($"Неверный ввод. Введите число от {min} до {max}: ");
            }
        }
    }
}