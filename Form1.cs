using EmployeeIterator.Iterator;
using EmployeeIterator.Models;

namespace EmployeeIterator
{
    public partial class Form1 : Form
    {
        private readonly EmployeeCollection _collection = new();

        public Form1()
        {
            InitializeComponent();
            FillCollection();
            RefreshGrid(_collection.CreateIterator(SortMode.ByAge));
        }

        // Наповнюємо колекцію
        private void FillCollection()
        {
            _collection.Add(new SalariedEmployee("Олена Коваль", 34, "Бухгалтер", 28000));
            _collection.Add(new SelfEmployed("Микола Бондар", 27, 45000));
            _collection.Add(new Unemployed("Ірина Савченко", 41, new DateTime(2024, 3, 15)));
            _collection.Add(new SalariedEmployee("Дмитро Лисенко",  22, "Розробник", 55000));
            _collection.Add(new SelfEmployed("Тетяна Мороз", 38, 18500));
            _collection.Add(new Unemployed("Василь Петренко", 29, new DateTime(2023, 11, 2)));
            _collection.Add(new SalariedEmployee("Світлана Гриценко",45, "Менеджер", 32000));
            _collection.Add(new SelfEmployed("Андрій Ткач", 31, 67000));
        }

        // Обходимо колекцію
        private void RefreshGrid(IEmployeeIterator iterator)
        {
            dgvEmployees.Rows.Clear();

            while (iterator.HasNext())
            {
                Employee emp = iterator.Next();

                dgvEmployees.Rows.Add(
                    emp.Name,
                    emp.Age,
                    emp.EmploymentType,
                    emp.Income == 0 ? "—" : $"{emp.Income:N0}₴"
                );
            }
        }

        private void btnIterate_Click(object sender, EventArgs e)
        {
            SortMode mode = rbAge.Checked ? SortMode.ByAge : SortMode.ByIncome;

            IEmployeeIterator iterator = _collection.CreateIterator(mode);

            RefreshGrid(iterator);

            lblStatus.Text = $"Обхід виконано. Сортування: {(mode == SortMode.ByAge ? "за віком" : "за доходом")}. " +
                             $"Елементів: {_collection.Count}.";
        }
    }
}
