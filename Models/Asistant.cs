namespace Models;

public class Asistant : Manager
{
    public Asistant(string name,bool issuccessful,decimal salary):base(name, issuccessful, salary)
    {}
    public void GetFeedBack(Employee employee)
    {
        if (employee.IsSuccessful)
        {
           GetPromotion(employee);
        }
    }
}
