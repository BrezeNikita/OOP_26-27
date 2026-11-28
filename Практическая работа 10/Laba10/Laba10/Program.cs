using Laba10;
using OrganizationLibrary;
using System;

namespace Lab10
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Лабораторная работа 10\n");
            string choice = "";

            while (choice != "0")
            {
                Console.Write("\nВведите номер части, выполнение которой хотите просмотреть: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Part1();
                        break;
                    case "2":
                        Part2();
                        break;
                    case "3":
                        Part3();
                        break;
                    case "0":
                        Console.WriteLine("Завершение выполнения программы...");
                        break;
                    default:
                        Console.WriteLine("Часть с введённым номером отсутствует");
                        break;
                }
            }
        }
        
        static void Part1()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("\nЧасть 1. Создание иерархии классов");

            Organization[] items = new Organization[]
            {
                new Organization(),
                new InsuranceCompany(),
                new ShipbuildingCompany(),
                new Factory(),
                new Library(),
                new Organization(),
                new InsuranceCompany(),
                new Factory()
            };

            foreach (Organization o in items)
                o.RandomInit();

            Console.WriteLine("\nПросмотр через виртуальный метод Show()\n");
            foreach (Organization o in items)
                o.Show();

            Console.WriteLine("\nПросмотр через обычный (невиртуальный) метод Print()");
            foreach (Organization o in items)
                o.Print();   // по типу ссылки

            Console.WriteLine("\nPrint() через ссылку производного типа");
            Library lib = new Library("Городская", 1950, 25, 120000, 4000);
            lib.Print();                 // Library.Print — по типу ссылки (раннее связывание)
            ((Organization)lib).Print();
            ((Organization)lib).Show();  // Library.Show — виртуальный, по типу объекта (позднее связывание)

            Console.WriteLine("\nКонструктор копирования и Equals");
            Factory f1 = new Factory("Заря", 1960, 800, "станки", 5);
            Factory f2 = new Factory(f1);
            Factory f3 = new Factory("Заря", 1960, 800, "насосы", 5);
            Console.WriteLine("f1.Equals(f2): " + f1.Equals(f2));
            Console.WriteLine("f1.Equals(f3): " + f1.Equals(f3));
            Console.WriteLine("f1.Equals(new Organization(...)): " +
                f1.Equals(new Organization("Заря", 1960, 800)));

            Console.WriteLine("\nВвод с клавиатуры (Init)");
            Console.Write("Ввести объект вручную? (y/n): ");
            if (Console.ReadLine() == "y")
            {
                Organization manual = new InsuranceCompany();
                manual.Init();
                manual.Show();
            }
        }

        static int IntEnter(string name)
        {
            var buf = "";
            int value;
            while (!int.TryParse(buf, out value))
            {
                Console.Write("Введите " + name + ": ");
                buf = Console.ReadLine();
            }
            return value;
        }
        static void Part2()
        {
            Console.WriteLine("\nЧасть 2. Динамическая идентификация типов\n");
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Organization[] items = new Organization[15];
            for (int i = 0; i < items.Length; i++)
            {
                switch (i % 5)
                {
                    case 0: 
                        items[i] = new Organization(); 
                        break;
                    case 1: 
                        items[i] = new InsuranceCompany(); 
                        break;
                    case 2: 
                        items[i] = new ShipbuildingCompany();
                        break;
                    case 3: 
                        items[i] = new Factory(); 
                        break;
                    default: 
                        items[i] = new Library(); 
                        break;
                }
                items[i].RandomInit();
            }

            Console.WriteLine("Сформированный массив:");
            for (int i = 0; i < items.Length; i++)
            {
                Console.Write("{0,2}. ", i + 1);
                items[i].Show();
            }

            string choice2 = "";

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Запросы:");
                Console.WriteLine("1 - Суммарный страховой фонд компаний с числом клиентов не менее заданного");
                Console.WriteLine("2 - Количество книг в библиотеках, основанных не ранее заданного года");
                Console.WriteLine("3 - Заводы с числом цехов не менее заданного");
                Console.WriteLine("4 - Количество объектов заданного типа");
                Console.WriteLine("0 - Выход");
                Console.Write("Ваш выбор: ");
                choice2 = Console.ReadLine();

                switch (choice2)
                {
                    case "1":
                        int minClients = IntEnter("минимальное число клиентов: ");
                        Console.WriteLine("Суммарный страховой фонд: {0:F2} млн руб.",
                            Queries.TotalInsuranceFund(items, minClients));
                        break;

                    case "2":
                        int year = IntEnter("год основания (не ранее): ");
                        Console.WriteLine("Всего книг: " + Queries.TotalBooks(items, year));
                        break;

                    case "3":
                        int minWorkshops = IntEnter("минимальное число цехов: ");
                        List<string> found = Queries.FactoriesByWorkshops(items, minWorkshops);
                        if (found.Count == 0)
                            Console.WriteLine("Заводов не найдено.");
                        else
                            foreach (string s in found)
                                Console.WriteLine(s);
                        break;

                    case "4":
                        Console.WriteLine("1 - Organization, 2 - InsuranceCompany, 3 - ShipbuildingCompany, 4 - Factory, 5 - Library");
                        Type t = null;
                        switch (IntEnter("номер типа: "))
                        {
                            case 1: t = typeof(Organization); break;
                            case 2: t = typeof(InsuranceCompany); break;
                            case 3: t = typeof(ShipbuildingCompany); break;
                            case 4: t = typeof(Factory); break;
                            case 5: t = typeof(Library); break;
                        }
                        if (t == null)
                        {
                            Console.WriteLine("Такого типа нет.");
                            break;
                        }
                        Console.WriteLine("Объектов типа {0} (typeof, точное совпадение): {1}", t.Name, Queries.CountExactType(items, t));
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неверный пункт меню.");
                        break;
                }
            }
        }
        static void ShowArray(Organization[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write((i + 1) + ". ");
                arr[i].Show();
            }
        }

        public static int BinarySearch(Organization[] arr, Organization key)
        {
            int left = 0;
            int right = arr.Length - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                int result = arr[mid].CompareTo(key);
                if (result == 0) 
                    return mid;
                if (result < 0) 
                    left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }
        static void Part3()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Часть 3. Абстрактные классы и интерфейсы");

            // 2: сортировка через IComparable 
            Organization[] items = new Organization[10];
            for (int i = 0; i < items.Length; i++)
            {
                if (i % 5 == 0) 
                    items[i] = new Organization();
                else if (i % 5 == 1) 
                    items[i] = new InsuranceCompany();
                else if (i % 5 == 2) 
                    items[i] = new ShipbuildingCompany();
                else if (i % 5 == 3) 
                    items[i] = new Factory();
                else 
                    items[i] = new Library();
                items[i].RandomInit();
            }

            Console.WriteLine("\nИсходный массив:");
            ShowArray(items);

            Array.Sort(items);
            Console.WriteLine("\nСортировка по названию (IComparable):");
            ShowArray(items);

            // 3: сортировка через IComparer и поиск
            Array.Sort(items, new SortByEmployees());
            Console.WriteLine("\nСортировка по числу сотрудников (IComparer):");
            ShowArray(items);

            Console.Write("Введите число сотрудников для поиска: ");
            int emp = Convert.ToInt32(Console.ReadLine());
            Organization key1 = new Organization("", 2000, emp);
            int index = Array.BinarySearch(items, key1, new SortByEmployees());
            if (index >= 0)
            {
                Console.Write("Найден элемент " + (index + 1) + ": ");
                items[index].Show();
            }
            else
                Console.WriteLine("Не найден");

            // 4: бинарный поиск 
            Array.Sort(items);
            Console.Write("\nВведите название для бинарного поиска: ");
            string name = Console.ReadLine();
            Organization key2 = new Organization(name, 2000, 0);
            index = BinarySearch(items, key2);
            if (index >= 0)
            {
                Console.Write("Найден элемент " + (index + 1) + ": ");
                items[index].Show();
            }
            else
                Console.WriteLine("Не найден");

            // 5-6: массив IInit
            Console.WriteLine("\nМассив IInit (RandomInit):");
            IInit[] list = new IInit[6];
            list[0] = new Organization();
            list[1] = new InsuranceCompany();
            list[2] = new ShipbuildingCompany();
            list[3] = new Factory();
            list[4] = new Library();
            list[5] = new Person();

            for (int i = 0; i < list.Length; i++)
                list[i].RandomInit();

            for (int i = 0; i < list.Length; i++)
            {
                if (list[i] is Organization)
                    ((Organization)list[i]).Show();
                else
                    ((Person)list[i]).Show();
            }

            Console.WriteLine("\nВвод человека с клавиатуры (Init):");
            list[5].Init();
            ((Person)list[5]).Show();

            // 7: клонирование
            Organization a = new Factory();
            a.RandomInit();
            a.Director.Name = "Иванов";
            a.Director.Age = 50;

            Organization c = a.ShallowCopy();              // поверхностная копия
            Organization d = (Organization)a.Clone();      // клон

            // сравнение по ссылке
            Console.WriteLine("Один и тот же директор (по ссылке) у a и c? " + ReferenceEquals(a.Director, c.Director));
            Console.WriteLine("Один и тот же директор (по ссылке) у a и d? " + ReferenceEquals(a.Director, d.Director));

            //сравнение по значению
            Console.WriteLine("Одинаковые директора (по значению) у a и c? " + a.Director.Equals(c.Director));
            Console.WriteLine("Одинаковые директора (по значению) у a и d? " + a.Director.Equals(d.Director));

            c.Director.Name = "Петров";
            Console.Write("Директор в a после изменения через c: ");
            a.Director.Show();

            d.Director.Name = "Сидоров";
            Console.Write("Директор в a после изменения через d: ");
            a.Director.Show();

        }
    }
}
