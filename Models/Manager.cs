namespace Models;

public class Manager : Employee
{
    public Manager(string name, bool issuccessful, decimal salary):base(name, issuccessful, salary)
    {}
    public Employee GetPromotion(Employee employee)
    {
        employee.Increase(100m);
        return employee;
    }
}
