using Models;
Employee emp = new Employee("John Doe", true, 3000);
Asistant assistant = new Asistant("Jane Smith", true, 2500);
assistant.GetFeedBack(emp);
Console.WriteLine($"Employee before promotion: {emp.Name}, Salary: 3000");
Console.WriteLine($"Employee after promotion: {emp.Name}, Salary: {emp.Salary}");