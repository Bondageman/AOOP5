using System;
using System.Collections.Generic;
using System.Linq;

namespace PayrollSystem
{
    public interface IEmployee
    {
        string Name { get; }
        double OvertimeHours { get; }
        double GetSalary();
        string GetDetails();
    }

    public class StaffEmployee : IEmployee
    {
        public string Name { get; set; }
        public double BaseRate { get; set; }
        public double WorkingHours { get; set; }
        public double OvertimeHours { get; set; }

        public double GetSalary() => BaseRate; // Оклад для штату
        public string GetDetails() => $"{Name} (Штатний)";
    }

    public class ContractorEmployee : IEmployee
    {
        public string Name { get; set; }
        public double HourlyRate { get; set; }
        public double WorkingHours { get; set; }
        public double OvertimeHours { get; set; }
        public double GetSalary() => HourlyRate * WorkingHours;
        public string GetDetails() => $"{Name} (Контрактор)";
    }

    public abstract class EmployeeDecorator : IEmployee
    {
        protected IEmployee _employee;
        public EmployeeDecorator(IEmployee employee) => _employee = employee;

        public virtual string Name => _employee.Name;
        public virtual double OvertimeHours => _employee.OvertimeHours;
        public virtual double GetSalary() => _employee.GetSalary();
        public virtual string GetDetails() => _employee.GetDetails();
    }

    public class QualificationDecorator : EmployeeDecorator
    {
        private string _level;
        private double _multiplier;

        public QualificationDecorator(IEmployee emp, string level, double multiplier) : base(emp)
        {
            _level = level;
            _multiplier = multiplier;
        }

        public override double GetSalary() => base.GetSalary() * _multiplier;
        public override string GetDetails() => base.GetDetails() + $", Рівень: {_level}";
    }

    public class BonusDecorator : EmployeeDecorator
    {
        private double _bonusAmount;
        public BonusDecorator(IEmployee emp, double bonus) : base(emp) => _bonusAmount = bonus;

        public override double GetSalary() => base.GetSalary() + _bonusAmount;
        public override string GetDetails() => base.GetDetails() + " + ПРЕМІЯ";
    }

    public class PayrollFacade
    {
        private List<IEmployee> _employees = new List<IEmployee>();

        public void AddEmployee(IEmployee emp) => _employees.Add(emp);

        public void UpdateQualification(string name, string level, double multiplier)
        {
            var emp = _employees.FirstOrDefault(e => e.Name == name);
            if (emp != null)
            {
                int index = _employees.IndexOf(emp);
                _employees[index] = new QualificationDecorator(emp, level, multiplier);
            }
        }

        public void ProcessTopPerformersBonus()
        {
            var top10 = _employees
                .OrderByDescending(e => e.OvertimeHours)
                .Take(10)
                .ToList();

            foreach (var emp in top10)
            {
                int index = _employees.IndexOf(emp);
                double currentSalary = emp.GetSalary();
                _employees[index] = new BonusDecorator(emp, currentSalary);
            }
        }

        public void PrintReport()
        {
            Console.WriteLine("\n=== ЗВІТ ПО ЗАРОБІТНІЙ ПЛАТІ ===");
            foreach (var emp in _employees)
            {
                Console.WriteLine($"{emp.GetDetails()} | Понаднормові: {emp.OvertimeHours}г. | До виплати: {emp.GetSalary():F2} грн.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            PayrollFacade payroll = new PayrollFacade();

            payroll.AddEmployee(new StaffEmployee { Name = "Іван", BaseRate = 20000, OvertimeHours = 15 });
            payroll.AddEmployee(new ContractorEmployee { Name = "Олена", HourlyRate = 500, WorkingHours = 160, OvertimeHours = 5 });
            payroll.AddEmployee(new StaffEmployee { Name = "Максим", BaseRate = 25000, OvertimeHours = 20 });

            payroll.UpdateQualification("Іван", "Middle", 1.5);
            payroll.UpdateQualification("Олена", "Senior", 2.0);
            
            payroll.UpdateQualification("Максим", "Almost-Senior-But-Cool", 1.8);

            payroll.ProcessTopPerformersBonus();

            payroll.PrintReport();

            Console.ReadKey();
        }
    }
}