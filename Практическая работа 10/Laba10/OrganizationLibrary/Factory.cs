using System;

namespace OrganizationLibrary
{
    // Завод
    public class Factory : Organization
    {
        private static readonly string[] products =
            { "станки", "подшипники", "трансформаторы", "автомобили", "кабель", "насосы" };

        protected string product;
        protected int workshopsCount;

        public string Product
        {
            get { return product; }
            set { product = string.IsNullOrWhiteSpace(value) ? "не указано" : value.Trim(); }
        }

        public int WorkshopsCount
        {
            get { return workshopsCount; }
            set { workshopsCount = value >= 1 ? value : 1; }
        }

        public Factory() : base()
        {
            Product = "не указано";
            WorkshopsCount = 1;
        }

        public Factory(string name, int year, int employees, string product, int workshops)
            : base(name, year, employees)
        {
            Product = product;
            WorkshopsCount = workshops;
        }

        public Factory(Factory other) : base(other)
        {
            product = other.product;
            workshopsCount = other.workshopsCount;
        }

        public new void Print()
        {
            Console.WriteLine("[Print из Factory] " + name);
        }

        public override void Show()
        {
            Console.WriteLine("Завод: \"{0}\", основан в {1} г., сотрудников: {2}, " +
                "продукция: {3}, цехов: {4}\n",
                name, foundationYear, employeesCount, product, workshopsCount);
        }

        public override void Init()
        {
            base.Init();
            Console.Write("Выпускаемая продукция: ");
            Product = Console.ReadLine();
            WorkshopsCount = ReadInt("Количество цехов: ");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Product = products[rnd.Next(products.Length)];
            WorkshopsCount = rnd.Next(1, 20);
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) 
                return false;
            Factory o = (Factory)obj;
            return product == o.product && workshopsCount == o.workshopsCount;
        }

        public override object Clone() 
        {
            Factory f = (Factory)base.Clone();
            return f;
        }
    }
}
