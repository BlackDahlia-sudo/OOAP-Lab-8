using EmployeeIterator.Models;

namespace EmployeeIterator.Iterator
{
    public class EmployeeIterator : IEmployeeIterator
    {
        private readonly List<Employee> _sorted;
        private int _position = 0;

        public EmployeeIterator(IEnumerable<Employee> employees, SortMode mode)
        {
            _sorted = mode switch
            {
                SortMode.ByAge => employees.OrderBy(e => e.Age).ToList(),
                SortMode.ByIncome => employees.OrderBy(e => e.Income).ToList(),
                _ => employees.ToList()
            };
        }

        public bool HasNext() => _position < _sorted.Count;

        public Employee Next()
        {
            if (!HasNext())
                throw new InvalidOperationException("Елементів більше немає.");

            return _sorted[_position++];
        }

        public void Reset() => _position = 0;
    }
}
