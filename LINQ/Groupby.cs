using System;
using System.Linq;

// class Employee
// {
//     public string Name;
//     public string Department;
// }

// class Program
// {
//     static void Main()
//     {
//         Employee[] employees = // to create an array of objects
//         {
//             new Employee { Name = "Rahul", Department = "IT" },
//             new Employee { Name = "Aman", Department = "HR" },
//             new Employee { Name = "Rohit", Department = "IT" },
//             new Employee { Name = "Priya", Department = "HR" },
//             new Employee { Name = "Karan", Department = "Sales" },
//             new Employee { Name = "Raj", Department = "IT" }
//         };

//         var result = employees.GroupBy(e => e.Department);

//         foreach (var group in result) // to acces group or departmentt
//         {
//             Console.WriteLine("Department: " + group.Key); // group.key tells on which base s we divide empluee eg IT,HR etc

//             foreach (var emp in group) // to access emp in department
//             {
//                 Console.WriteLine(emp.Name);
//             }

//             Console.WriteLine();
//         }
//     }
// }

// with anonymous array

// here we dont need to create class explicitly

class Program
{
    static void Main()
    {
        var employees = new[]
        {
            new { Name = "Rahul", Department = "IT" },
            new { Name = "Aman", Department = "HR" },
            new { Name = "Rohit", Department = "IT" },
            new { Name = "Priya", Department = "HR" },
            new { Name = "Karan", Department = "Sales" },
            new { Name = "Raj", Department = "IT" }
        };

        var result = employees.GroupBy(e => e.Department);

        foreach (var group in result)
        {
            Console.WriteLine("Department: " + group.Key);

            foreach (var emp in group)
            {
                Console.WriteLine(emp.Name);
            }

            Console.WriteLine();
        }
    }
}