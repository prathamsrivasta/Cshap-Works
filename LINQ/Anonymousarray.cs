using System;

class Program
{
    static void Main()
    {
        var employees = new[]
        {
            new { EmpId = 101, Name = "Rahul" },
            new { EmpId = 102, Name = "Aman" },
            new { EmpId = 103, Name = "Rohit" }
        };

        foreach (var emp in employees)
        {
            Console.WriteLine(emp.EmpId + " " + emp.Name);
        }
    }
}