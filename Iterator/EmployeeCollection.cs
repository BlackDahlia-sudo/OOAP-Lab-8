using EmployeeIterator.Models;

namespace EmployeeIterator.Iterator
{
    public class EmployeeCollection : IEmployeeCollection
    {
        private readonly List<Employee> _employees = new();

        public void Add(Employee employee) => _employees.Add(employee);

        public int Count => _employees.Count;

        public IEmployeeIterator CreateIterator(SortMode mode) =>
            new EmployeeIterator(_employees, mode);
    }
}
