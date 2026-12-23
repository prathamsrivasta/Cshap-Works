using System;
using System.Threading.Tasks;

class Program
{
    static async Task<int> Divide(int a, int b)
    {
        Console.WriteLine("Dividing....");

        await Task.Delay(5000);

        return a / b;
    }



    static async Task Main()
    {
        try
        {
            int res = await Divide(100, 0);
            Console.WriteLine($"the result is: {res}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Error: Async method ke andar 0 se divide nahi kar sakte!");
        }
        finally
        {
            Console.WriteLine("Kaam khatam (finally block hamesha chalta hai).");
        }
    }
}