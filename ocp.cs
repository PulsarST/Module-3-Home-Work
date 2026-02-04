namespace module3hw;

public abstract class Employee(string name, double baseSalary, double bonus)
{
    public string Name { get; set; } = name;
    public double BaseSalary { get; set; } = baseSalary;
    public double Bonus { get; set; } = bonus;
}

public class Freelancer(string name, double baseSalary, double bonus) : Employee(name, baseSalary, bonus)
{ }

public class Intern(string name, double baseSalary, double bonus) : Employee(name, baseSalary, bonus)
{ }

public class EmployeeSalaryCalculator
{
    public double CalculateSalary(Employee employee)
    {
        return employee.BaseSalary * employee.Bonus;
    }
}
