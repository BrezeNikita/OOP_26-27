using System;
using System.Globalization;

namespace OrganizationLibrary
{
    // Организация
    public class Organization : IInit, IComparable, ICloneable
    {
        protected static readonly Random rnd = new Random();
        private static readonly string[] names = { "Альфа", "Вектор", "Горизонт", "Меридиан", "Орион", "Север", "Прогресс", "Заря" };

        protected string name;
        protected int foundationYear;
        protected int employeesCount;

        public string Name
        {
            get { return name; }
            set { name = string.IsNullOrWhiteSpace(value) ? "Без названия" : value.Trim(); }
        }

        public int FoundationYear
        {
            get { return foundationYear; }
            set { foundationYear = (value >= 1800 && value <= DateTime.Now.Year) ? value : DateTime.Now.Year; }
        }

        public int EmployeesCount
        {
            get { return employeesCount; }
            set { employeesCount = value >= 0 ? value : 0; }
        }

        // Часть 3. Пункт 7. Чтобы показать разницу между поверхностным копированием и клонированием
        public Person Director { get; set; } = new Person();

        // конструкторы
        public Organization()
        {
            Name = "Без названия";
            FoundationYear = DateTime.Now.Year;
            EmployeesCount = 0;
        }

        public Organization(string name, int foundationYear, int employeesCount)
        {
            Name = name;
            FoundationYear = foundationYear;
            EmployeesCount = employeesCount;
        }

        public Organization(Organization other)
        {
            name = other.name;
            foundationYear = other.foundationYear;
            employeesCount = other.employeesCount;
        }

        public void Print()
        {
            Console.WriteLine("[Print из Organization] " + name);
        }

        public virtual void Show()
        {
            Console.WriteLine("Организация: \"{0}\", основана в {1} г., сотрудников: {2}\n",
                name, foundationYear, employeesCount);
        }

        public virtual void Init()
        {
            Console.Write("Название: ");
            Name = Console.ReadLine();
            FoundationYear = ReadInt("Год основания: ");
            EmployeesCount = ReadInt("Количество сотрудников: ");
        }

        public virtual void RandomInit()
        {
            Name = names[rnd.Next(names.Length)];
            FoundationYear = rnd.Next(1900, DateTime.Now.Year + 1);
            EmployeesCount = rnd.Next(10, 5000);
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) 
                return false;
            Organization o = (Organization)obj;
            return name == o.name && foundationYear == o.foundationYear && employeesCount == o.employeesCount;
        }

        protected static int ReadInt(string prompt)
        {
            int result;
            Console.Write(prompt);
            while (!int.TryParse(Console.ReadLine(), out result))
                Console.Write("Нужно целое число, повторите: ");
            return result;
        }

        protected static double ReadDouble(string prompt)
        {
            double result;
            Console.Write(prompt);
            while (!double.TryParse((Console.ReadLine() ?? "").Replace(',', '.'),
                       NumberStyles.Float, CultureInfo.InvariantCulture, out result))
                Console.Write("Нужно число, повторите: ");
            return result;
        }

        public int CompareTo(object obj)
        {
            Organization o = (Organization)obj;
            return string.Compare(name, o.name);
        }

        public virtual object Clone()
        {
            Organization o = (Organization)MemberwiseClone();
            o.Director = new Person();
            o.Director.Name = Director.Name;
            o.Director.Age = Director.Age;
            return o;
        }

        public Organization ShallowCopy()
        {
            return (Organization)MemberwiseClone();
        }
    }
}
