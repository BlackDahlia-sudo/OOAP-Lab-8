namespace EmployeeIterator.Models
{
    // Самозайнятий працівник
    public class SelfEmployed : Employee
    {
        public double MonthlyIncome { get; set; }

        public SelfEmployed(string name, int age, double monthlyIncome)
            : base(name, age)
        {
            MonthlyIncome = monthlyIncome;
        }

        public override double Income => MonthlyIncome;
        public override string EmploymentType => "Самозайнятий";
    }

    // Працівник з постійним окладом
    public class SalariedEmployee : Employee
    {
        public string Position { get; set; }
        public double Salary { get; set; }

        public SalariedEmployee(string name, int age, string position, double salary)
            : base(name, age)
        {
            Position = position;
            Salary = salary;
        }

        public override double Income => Salary;
        public override string EmploymentType => $"Найманий ({Position})";
    }

    // Тимчасово безробітний
    public class Unemployed : Employee
    {
        public DateTime RegisteredAt { get; set; }

        public Unemployed(string name, int age, DateTime registeredAt)
            : base(name, age)
        {
            RegisteredAt = registeredAt;
        }

        public override double Income => 0;
        public override string EmploymentType => $"Безробітний (з {RegisteredAt:dd.MM.yyyy})";
    }
}
