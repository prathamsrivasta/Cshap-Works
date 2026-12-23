using System;
using System.Threading.Tasks;

class Program
{
    static async Task Task1()
    {
        Console.WriteLine("Task1 Started");

        await Task.Delay(5000);

        Console.WriteLine("Task1 Completed");
    }
    static async Task Task2()
    {
        Console.WriteLine("Task2 Started");

        await Task.Delay(3000);

        Console.WriteLine("Task2 Completed");
    }
    static async Task Task3()
    {
        Console.WriteLine("Task3 Started");

        await Task.Delay(1000);

        Console.WriteLine("Task3 Completed");
    }

    static async Task Main()
    {
        // parallel task execution
        Task t1 = Task1(); // 5 seconds
        Task t2 = Task2(); // 3 seconds
        Task t3 = Task3(); // 1 second

        // Teeno ke complete hone ka wait karo
        await Task.WhenAll(t1, t2, t3);
    }
}