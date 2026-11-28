using System;

namespace OrganizationLibrary
{
    // Библиотека
    public class Library : Organization
    {
        protected int booksCount;
        protected int readersCount;

        public int BooksCount
        {
            get { return booksCount; }
            set { booksCount = value >= 0 ? value : 0; }
        }

        public int ReadersCount
        {
            get { return readersCount; }
            set { readersCount = value >= 0 ? value : 0; }
        }

        public Library() : base()
        {
            BooksCount = 0;
            ReadersCount = 0;
        }

        public Library(string name, int year, int employees, int books, int readers)
            : base(name, year, employees)
        {
            BooksCount = books;
            ReadersCount = readers;
        }

        public Library(Library other) : base(other)
        {
            booksCount = other.booksCount;
            readersCount = other.readersCount;
        }

        public new void Print()
        {
            Console.WriteLine("[Print из Library] " + name);
        }

        public override void Show()
        {
            Console.WriteLine("Библиотека: \"{0}\", основана в {1} г., сотрудников: {2}, " +
                "книг: {3}, читателей: {4}\n",
                name, foundationYear, employeesCount, booksCount, readersCount);
        }

        public override void Init()
        {
            base.Init();
            BooksCount = ReadInt("Количество книг: ");
            ReadersCount = ReadInt("Количество читателей: ");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            BooksCount = rnd.Next(1000, 1000000);
            ReadersCount = rnd.Next(50, 20000);
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) 
                return false;
            Library o = (Library)obj;
            return booksCount == o.booksCount && readersCount == o.readersCount;
        }

        public override object Clone()
        {
            Library f = (Library)base.Clone();
            return f;
        }
    }
}
