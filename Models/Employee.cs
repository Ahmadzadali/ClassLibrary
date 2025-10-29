namespace Models;

public class Employee
{
    public string Name { get; set; }
    public bool IsSuccessful { get; set; }
    public decimal Salary { get;  private set; }
    public Employee(string name,bool issuccessful ,decimal salary)
    {
        Name = name;
        IsSuccessful = issuccessful;
        Salary = salary;
    }
    public decimal Increase(decimal salary)
    {
        Salary += salary;
        return Salary;
    }
}


