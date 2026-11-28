using System;

namespace OrganizationLibrary
{
    // Судостроительная компания
    public class ShipbuildingCompany : Organization
    {
        protected int shipsBuilt;
        protected int slipwaysCount;

        public int ShipsBuilt
        {
            get { return shipsBuilt; }
            set { shipsBuilt = value >= 0 ? value : 0; }
        }

        public int SlipwaysCount
        {
            get { return slipwaysCount; }
            set { slipwaysCount = value >= 1 ? value : 1; }
        }

        public ShipbuildingCompany() : base()
        {
            ShipsBuilt = 0;
            SlipwaysCount = 1;
        }

        public ShipbuildingCompany(string name, int year, int employees, int ships, int slipways)
            : base(name, year, employees)
        {
            ShipsBuilt = ships;
            SlipwaysCount = slipways;
        }

        public ShipbuildingCompany(ShipbuildingCompany other) : base(other)
        {
            shipsBuilt = other.shipsBuilt;
            slipwaysCount = other.slipwaysCount;
        }

        public new void Print()
        {
            Console.WriteLine("[Print из ShipbuildingCompany] " + name);
        }

        public override void Show()
        {
            Console.WriteLine("Судостроительная компания: \"{0}\", основана в {1} г., сотрудников: {2}, " +
                "построено судов: {3}, стапелей: {4}\n",
                name, foundationYear, employeesCount, shipsBuilt, slipwaysCount);
        }

        public override void Init()
        {
            base.Init();
            ShipsBuilt = ReadInt("Построено судов: ");
            SlipwaysCount = ReadInt("Количество стапелей: ");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            ShipsBuilt = rnd.Next(0, 500);
            SlipwaysCount = rnd.Next(1, 15);
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) 
                return false;
            ShipbuildingCompany o = (ShipbuildingCompany)obj;
            return shipsBuilt == o.shipsBuilt && slipwaysCount == o.slipwaysCount;
        }

        public override object Clone()
        {
            ShipbuildingCompany f = (ShipbuildingCompany)base.Clone();
            return f;
        }

    }
}
