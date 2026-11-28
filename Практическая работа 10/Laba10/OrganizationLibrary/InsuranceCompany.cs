using System;

namespace OrganizationLibrary
{
    // Страховая компания
    public class InsuranceCompany : Organization
    {
        protected double insuranceFund;
        protected int clientsCount;

        public double InsuranceFund
        {
            get { return insuranceFund; }
            set { insuranceFund = value >= 0 ? value : 0; }
        }

        public int ClientsCount
        {
            get { return clientsCount; }
            set { clientsCount = value >= 0 ? value : 0; }
        }

        public InsuranceCompany() : base()
        {
            InsuranceFund = 0;
            ClientsCount = 0;
        }

        public InsuranceCompany(string name, int year, int employees, double fund, int clients)
            : base(name, year, employees)
        {
            InsuranceFund = fund;
            ClientsCount = clients;
        }

        public InsuranceCompany(InsuranceCompany other) : base(other)
        {
            insuranceFund = other.insuranceFund;
            clientsCount = other.clientsCount;
        }

        public new void Print()
        {
            Console.WriteLine("[Print из InsuranceCompany] " + name);
        }

        public override void Show()
        {
            Console.WriteLine("Страховая компания: \"{0}\", основана в {1} г., сотрудников: {2}, " +
                "страховой фонд: {3:F2} млн руб., клиентов: {4}\n",
                name, foundationYear, employeesCount, insuranceFund, clientsCount);
        }

        public override void Init()
        {
            base.Init();
            InsuranceFund = ReadDouble("Страховой фонд (млн руб.): ");
            ClientsCount = ReadInt("Количество клиентов: ");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            InsuranceFund = Math.Round(rnd.NextDouble() * 10000, 2);
            ClientsCount = rnd.Next(100, 100000);
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) 
                return false;
            InsuranceCompany o = (InsuranceCompany)obj;
            return Math.Abs(insuranceFund - o.insuranceFund) < 1e-9 && clientsCount == o.clientsCount;
        }

        public override object Clone()
        {
            InsuranceCompany f = (InsuranceCompany)base.Clone();
            return f;
        }
    }
}
