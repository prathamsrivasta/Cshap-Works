using System;
using System.Threading.Tasks;

class Program
{
    static async Task<int> Sum(int a, int b)
    {
        Console.WriteLine("Calculating sum....");

        await Task.Delay(5000);

        return a+b;
    }
    
    

    static async Task Main()
    {
       int res = await Sum(5,8);
       Console.WriteLine($"Sum is: {res}");
    }
}