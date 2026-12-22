using System;
using System.Linq;

class Employee
{
    public string Name;
    public int Salary;
}

class Program
{
    static void Main()
    {
        Employee[] emp =
        {
            new Employee { Name = "Rahul", Salary = 25000 },
            new Employee { Name = "Aman", Salary = 35000 },
            new Employee { Name = "Rohit", Salary = 45000 },
            new Employee { Name = "Priya", Salary = 28000 }
            
        };

        var res=emp.Where(e=>e.Salary>30000); // to filter data

        foreach (var i in res)
        {
            Console.WriteLine(i.Name + " - " + i.Salary);
        }
       

    }
}