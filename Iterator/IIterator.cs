using EmployeeIterator.Models;

namespace EmployeeIterator.Iterator
{
    // Режим сортування
    public enum SortMode
    {
        ByAge,
        ByIncome
    }

    // Інтерфейс ітератора
    public interface IEmployeeIterator
    {
        bool HasNext();
        Employee Next();
        void Reset();
    }

    // Інтерфейс колекції
    public interface IEmployeeCollection
    {
        IEmployeeIterator CreateIterator(SortMode mode);
    }
}
