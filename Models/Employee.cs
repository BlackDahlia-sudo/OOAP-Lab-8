namespace EmployeeIterator.Models
{
    public abstract class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }

        protected Employee(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public abstract double Income { get; }

        public abstract string EmploymentType { get; }

        public override string ToString() =>
            $"{Name}, {Age} р., {EmploymentType}, дохід: {Income}₴";
    }
}
