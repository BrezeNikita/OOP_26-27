using System;

namespace OrganizationLibrary
{
    // Класс вне иерархии Organization, реализует только интерфейс IInit
    public class Person : IInit
    {
        private static Random rnd = new Random();
        private string name;
        private int age;

        public string Name
        {
            get { return name; }
            set { name = string.IsNullOrWhiteSpace(value) ? "Без имени" : value; }
        }

        public int Age
        {
            get { return age; }
            set { age = (value >= 0 && value <= 120) ? value : 0; }
        }

        public Person()
        {
            Name = "Без имени";
            Age = 0;
        }

        public void Show()
        {
            Console.WriteLine("Человек: " + name + ", возраст: " + age);
        }

        public void Init()
        {
            Console.Write("Имя: ");
            Name = Console.ReadLine();
            Console.Write("Возраст: ");
            Age = Convert.ToInt32(Console.ReadLine());
        }

        public void RandomInit()
        {
            Name = "Никита номер " + rnd.Next(1, 100);
            Age = rnd.Next(18, 70);
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) 
                return false;
            Person p = (Person)obj;
            return Name == p.Name && Age == p.Age;
        }
    }
}
