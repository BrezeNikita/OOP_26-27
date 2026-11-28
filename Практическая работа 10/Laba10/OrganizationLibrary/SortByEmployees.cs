using System.Collections;

namespace OrganizationLibrary
{
    public class SortByEmployees : IComparer
    {
        int IComparer.Compare(object ob1, object ob2)
        {
            Organization o1 = (Organization)ob1;
            Organization o2 = (Organization)ob2;
            return o1.EmployeesCount.CompareTo(o2.EmployeesCount);
        }
    }
}
