using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Laba10;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OrganizationLibrary;
using Library = OrganizationLibrary.Library;

namespace Lab10Tests
{
    static class ConsoleHelper
    {
        private static readonly object locker = new object();

        public static string Run(Action action, string input = "")
        {
            lock (locker)
            {
                TextReader oldIn = Console.In;
                TextWriter oldOut = Console.Out;
                StringWriter writer = new StringWriter();
                Console.SetIn(new StringReader(input));
                Console.SetOut(writer);
                try
                {
                    action();
                }
                finally
                {
                    Console.SetIn(oldIn);
                    Console.SetOut(oldOut);
                }
                return writer.ToString();
            }
        }
    }

    [TestClass]
    public class OrganizationTests
    {
        [TestMethod]
        public void ConstructorsAndEquals()
        {
            Organization def = new Organization();
            Assert.AreEqual("Без названия", def.Name);
            Assert.AreEqual(0, def.EmployeesCount);

            Organization o = new Organization("Альфа", 1990, 100);
            Assert.IsTrue(o.Equals(new Organization(o)));
            Assert.IsFalse(o.Equals(new Organization("Альфа", 1990, 101)));
            Assert.IsFalse(o.Equals(null));
            Assert.IsFalse(o.Equals(new Factory("Альфа", 1990, 100, "станки", 1)));
        }

        [TestMethod]
        public void PropertiesValidation()
        {
            Organization o = new Organization();
            o.Name = "   ";
            Assert.AreEqual("Без названия", o.Name);
            o.FoundationYear = 1700;
            Assert.AreEqual(DateTime.Now.Year, o.FoundationYear);
            o.EmployeesCount = -5;
            Assert.AreEqual(0, o.EmployeesCount);
        }

        [TestMethod]
        public void CompareToAndSort()
        {
            Organization a = new Organization("Альфа", 2000, 10);
            Organization b = new Organization("Вектор", 2000, 10);
            Assert.IsTrue(a.CompareTo(b) < 0);
            Organization[] arr = { b, a };
            Array.Sort(arr);
            Assert.AreEqual("Альфа", arr[0].Name);
        }

        [TestMethod]
        public void CloneAndShallowCopy()
        {
            Organization o = new Organization("А", 2000, 10);
            o.Director.Name = "Иванов";
            Organization shallow = o.ShallowCopy();
            Organization clone = (Organization)o.Clone();
            Assert.AreSame(o.Director, shallow.Director);
            Assert.AreNotSame(o.Director, clone.Director);
            Assert.IsTrue(o.Director.Equals(clone.Director));
        }

        [TestMethod]
        public void RandomInitShowPrintInit()
        {
            Organization o = new Organization();
            o.RandomInit();
            Assert.IsTrue(o.EmployeesCount >= 10);
            string text = ConsoleHelper.Run(() => { o.Show(); o.Print(); });
            Assert.IsTrue(text.Contains("Организация"));
            Assert.IsTrue(text.Contains("[Print из Organization]"));
            ConsoleHelper.Run(() => o.Init(), "Тест\nabc\n1990\n100\n");
            Assert.AreEqual("Тест", o.Name);
            Assert.AreEqual(1990, o.FoundationYear);
            Assert.AreEqual(100, o.EmployeesCount);
        }
    }

    [TestClass]
    public class InsuranceCompanyTests
    {
        [TestMethod]
        public void ConstructorsPropertiesEqualsClone()
        {
            InsuranceCompany c = new InsuranceCompany("Страх", 2000, 50, 123.5, 300);
            Assert.AreEqual(123.5, c.InsuranceFund, 1e-9);
            Assert.IsTrue(c.Equals(new InsuranceCompany(c)));
            Assert.IsFalse(c.Equals(new InsuranceCompany("Страх", 2000, 50, 1, 300)));
            Assert.IsFalse(c.Equals(new Organization("Страх", 2000, 50)));
            Assert.AreEqual(typeof(InsuranceCompany), c.Clone().GetType());

            InsuranceCompany d = new InsuranceCompany();
            d.InsuranceFund = -1;
            d.ClientsCount = -1;
            Assert.AreEqual(0, d.InsuranceFund, 1e-9);
            Assert.AreEqual(0, d.ClientsCount);
        }

        [TestMethod]
        public void RandomInitShowPrintInit()
        {
            InsuranceCompany c = new InsuranceCompany();
            c.RandomInit();
            Assert.IsTrue(c.ClientsCount >= 100);
            string text = ConsoleHelper.Run(() => { c.Show(); c.Print(); });
            Assert.IsTrue(text.Contains("Страховая компания"));
            Assert.IsTrue(text.Contains("[Print из InsuranceCompany]"));
            ConsoleHelper.Run(() => c.Init(), "Страх\n2000\n10\n12,5\n300\n");
            Assert.AreEqual(12.5, c.InsuranceFund, 1e-9);
            Assert.AreEqual(300, c.ClientsCount);
        }
    }

    [TestClass]
    public class ShipbuildingCompanyTests
    {
        [TestMethod]
        public void ConstructorsPropertiesEqualsClone()
        {
            ShipbuildingCompany s = new ShipbuildingCompany("Верфь", 1950, 500, 40, 6);
            Assert.AreEqual(40, s.ShipsBuilt);
            Assert.IsTrue(s.Equals(new ShipbuildingCompany(s)));
            Assert.IsFalse(s.Equals(new ShipbuildingCompany("Верфь", 1950, 500, 41, 6)));
            Assert.IsFalse(s.Equals(new Organization("Верфь", 1950, 500)));
            Assert.AreEqual(typeof(ShipbuildingCompany), s.Clone().GetType());

            ShipbuildingCompany d = new ShipbuildingCompany();
            d.ShipsBuilt = -3;
            d.SlipwaysCount = 0;
            Assert.AreEqual(0, d.ShipsBuilt);
            Assert.AreEqual(1, d.SlipwaysCount);
        }

        [TestMethod]
        public void RandomInitShowPrintInit()
        {
            ShipbuildingCompany s = new ShipbuildingCompany();
            s.RandomInit();
            Assert.IsTrue(s.SlipwaysCount >= 1);
            string text = ConsoleHelper.Run(() => { s.Show(); s.Print(); });
            Assert.IsTrue(text.Contains("Судостроительная компания"));
            Assert.IsTrue(text.Contains("[Print из ShipbuildingCompany]"));
            ConsoleHelper.Run(() => s.Init(), "Верфь\n1990\n100\n20\n3\n");
            Assert.AreEqual(20, s.ShipsBuilt);
            Assert.AreEqual(3, s.SlipwaysCount);
        }
    }

    [TestClass]
    public class FactoryTests
    {
        [TestMethod]
        public void ConstructorsPropertiesEqualsClone()
        {
            Factory f = new Factory("Заря", 1960, 800, "станки", 5);
            Assert.AreEqual("станки", f.Product);
            Assert.IsTrue(f.Equals(new Factory(f)));
            Assert.IsFalse(f.Equals(new Factory("Заря", 1960, 800, "насосы", 5)));
            Assert.IsFalse(f.Equals(new Organization("Заря", 1960, 800)));
            Assert.AreEqual(typeof(Factory), f.Clone().GetType());

            Factory d = new Factory();
            d.Product = " ";
            d.WorkshopsCount = 0;
            Assert.AreEqual("не указано", d.Product);
            Assert.AreEqual(1, d.WorkshopsCount);
        }

        [TestMethod]
        public void RandomInitShowPrintInit()
        {
            Factory f = new Factory();
            f.RandomInit();
            Assert.IsTrue(f.WorkshopsCount >= 1);
            string text = ConsoleHelper.Run(() => { f.Show(); f.Print(); });
            Assert.IsTrue(text.Contains("Завод"));
            Assert.IsTrue(text.Contains("[Print из Factory]"));
            ConsoleHelper.Run(() => f.Init(), "Завод\n1990\n100\nнасосы\n4\n");
            Assert.AreEqual("насосы", f.Product);
            Assert.AreEqual(4, f.WorkshopsCount);
        }
    }

    [TestClass]
    public class LibraryTests
    {
        [TestMethod]
        public void ConstructorsPropertiesEqualsClone()
        {
            Library l = new Library("Городская", 1950, 25, 120000, 4000);
            Assert.AreEqual(120000, l.BooksCount);
            Assert.IsTrue(l.Equals(new Library(l)));
            Assert.IsFalse(l.Equals(new Library("Городская", 1950, 25, 1, 4000)));
            Assert.IsFalse(l.Equals(new Organization("Городская", 1950, 25)));
            Assert.AreEqual(typeof(Library), l.Clone().GetType());

            Library d = new Library();
            d.BooksCount = -1;
            d.ReadersCount = -1;
            Assert.AreEqual(0, d.BooksCount);
            Assert.AreEqual(0, d.ReadersCount);
        }

        [TestMethod]
        public void RandomInitShowPrintInit()
        {
            Library l = new Library();
            l.RandomInit();
            Assert.IsTrue(l.BooksCount >= 1000);
            string text = ConsoleHelper.Run(() => { l.Show(); l.Print(); });
            Assert.IsTrue(text.Contains("Библиотека"));
            Assert.IsTrue(text.Contains("[Print из Library]"));
            ConsoleHelper.Run(() => l.Init(), "Биб\n1990\n100\n5000\n300\n");
            Assert.AreEqual(5000, l.BooksCount);
            Assert.AreEqual(300, l.ReadersCount);
        }
    }

    [TestClass]
    public class PersonTests
    {
        [TestMethod]
        public void PersonWorks()
        {
            Person p = new Person();
            Assert.AreEqual("Без имени", p.Name);
            p.Name = "";
            p.Age = 121;
            Assert.AreEqual("Без имени", p.Name);
            Assert.AreEqual(0, p.Age);

            ConsoleHelper.Run(() => p.Init(), "Иван\n25\n");
            Person same = new Person();
            same.Name = "Иван";
            same.Age = 25;
            Assert.IsTrue(p.Equals(same));
            Assert.IsFalse(p.Equals(null));

            p.RandomInit();
            Assert.IsTrue(p.Age >= 18);
            string text = ConsoleHelper.Run(() => p.Show());
            Assert.IsTrue(text.Contains("Человек"));
        }
    }

    [TestClass]
    public class SortByEmployeesTests
    {
        [TestMethod]
        public void SortAndSearch()
        {
            Organization[] arr =
            {
                new Organization("А", 2000, 300),
                new Organization("Б", 2000, 100),
                new Organization("В", 2000, 200)
            };
            IComparer comparer = new SortByEmployees();
            Assert.IsTrue(comparer.Compare(arr[1], arr[0]) < 0);
            Array.Sort(arr, comparer);
            Assert.AreEqual(100, arr[0].EmployeesCount);
            Assert.AreEqual(1, Array.BinarySearch(arr, new Organization("", 2000, 200), comparer));
            Assert.IsTrue(Array.BinarySearch(arr, new Organization("", 2000, 250), comparer) < 0);
        }
    }

    [TestClass]
    public class QueriesTests
    {
        [TestMethod]
        public void AllQueries()
        {
            Organization[] arr =
            {
                new Organization(),
                new InsuranceCompany("А", 2000, 10, 100.5, 50),
                new InsuranceCompany("Б", 2000, 10, 200, 500),
                new Library("Л1", 1990, 5, 1000, 10),
                new Library("Л2", 2010, 5, 2000, 10),
                new Factory("З1", 2000, 10, "станки", 3),
                new Factory("З2", 2000, 10, "насосы", 7)
            };
            Assert.AreEqual(300.5, Queries.TotalInsuranceFund(arr, 0), 1e-9);
            Assert.AreEqual(200, Queries.TotalInsuranceFund(arr, 100), 1e-9);
            Assert.AreEqual(3000, Queries.TotalBooks(arr, 1900));
            Assert.AreEqual(2000, Queries.TotalBooks(arr, 2000));
            Assert.AreEqual(2, Queries.FactoriesByWorkshops(arr, 1).Count);
            Assert.AreEqual("З2 (цехов: 7)", Queries.FactoriesByWorkshops(arr, 5)[0]);
            Assert.AreEqual(2, Queries.CountExactType(arr, typeof(InsuranceCompany)));
            Assert.AreEqual(1, Queries.CountExactType(arr, typeof(Organization)));
        }
    }

    [TestClass]
    public class ProgramTests
    {
        [TestMethod]
        public void BinarySearch_FindsAndNotFinds()
        {
            Organization[] arr =
            {
                new Organization("Альфа", 2000, 1),
                new Organization("Вектор", 2000, 1),
                new Organization("Горизонт", 2000, 1)
            };
            Assert.AreEqual(1, Lab10.Program.BinarySearch(arr, new Organization("Вектор", 2000, 0)));
            Assert.AreEqual(0, Lab10.Program.BinarySearch(arr, new Organization("Альфа", 2000, 0)));
            Assert.AreEqual(-1, Lab10.Program.BinarySearch(arr, new Organization("Яблоко", 2000, 0)));
        }

        
    }
}