using System;
using System.Collections.Generic;
using OrganizationLibrary;

namespace Laba10
{
    // Запросы к массиву объектов иерархии
    public static class Queries
    {
        // Запрос 1: суммарный страховой фонд страховых компаний с числом клиентов не менее заданного
        public static double TotalInsuranceFund(Organization[] arr, int minClients)
        {
            double sum = 0;
            foreach (Organization o in arr)
                if (o is InsuranceCompany)
                {
                    InsuranceCompany ic = (InsuranceCompany)o;
                    if (ic.ClientsCount >= minClients)
                        sum += ic.InsuranceFund;
                }
            return sum;
        }

        // Запрос 2: количество книг во всех библиотеках, основанных не ранее указанного года
        public static int TotalBooks(Organization[] arr, int year)
        {
            int sum = 0;
            foreach (Organization o in arr)
            {
                Library lib = o as Library;
                if (lib != null && lib.FoundationYear >= year)
                    sum += lib.BooksCount;
            }
            return sum;
        }

        // Запрос 3: названия заводов с числом цехов не менее заданного
        public static List<string> FactoriesByWorkshops(Organization[] arr, int minWorkshops)
        {
            List<string> result = new List<string>();
            foreach (Organization o in arr)
            {
                Factory f = o as Factory;
                if (f != null && f.WorkshopsCount >= minWorkshops)
                    result.Add(f.Name + " (цехов: " + f.WorkshopsCount + ")");
            }
            return result;
        }

        // Запрос 4: количество объектов точно заданного типа
        public static int CountExactType(Organization[] arr, Type type)
        {
            int count = 0;
            foreach (Organization o in arr)
                if (o.GetType() == type)
                    count++;
            return count;
        }
    }
}
