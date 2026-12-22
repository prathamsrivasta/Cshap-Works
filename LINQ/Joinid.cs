using System;
using System.Linq;

class Program
{
    static void Main()
    {

        var Employee = new[] // Anonymous array in this we store objects without explicitly creating class
        {
            new { EmpId = 101, Name = "Rahul" },
            new { EmpId = 102, Name = "Aman" },
            new { EmpId = 103, Name = "Rohit" }
        };

        var Department = new[]
        {
            new { EmpId = 101, Department = "IT" },
            new { EmpId = 102, Department = "HR" },
            new { EmpId = 103, Department = "Sales" }
        };

        var res = Employee.Join( // join parameters
            Department, // second collection jiske saath join karna hai
            e => e.EmpId, // first collection ki matching key/column
            d => d.EmpId, // second collection ki matching key/column
            (e, d) => new // jo match hone ke baad data chahiye hame
            {
                e.Name,
                d.Department

            });


        foreach (var item in res)
        {
            Console.WriteLine(item.Name + " - " + item.Department);
        }

    }
}