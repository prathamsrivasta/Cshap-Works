using System;
using System.Threading;

class Program
{
    static void Task1()
    {
        Console.WriteLine("Task1 started");
        Thread.Sleep(5000); // blocks current thread for 3 seconds
        Console.WriteLine("Task1 Completed");
    }

    static void Task2()
    {
        Console.WriteLine("Task2 started");
        Thread.Sleep(4000); // blocks current thread for 3 seconds
        Console.WriteLine("Task2 Completed");
    }
    static void Task3()
    {
        Console.WriteLine("Task3 started");
        Thread.Sleep(1000); // blocks current thread for 3 seconds
        Console.WriteLine("Task3 Completed");
    }    static void Main()
    {
        Task1(); // it will work in sequence task1,2,3 and tasks its rev once to complete first
        Task2();
        Task3();


    }
}