using System;
class Program
{
    static void Main()
    {
        int[] num={2,3,4,5,6,7};

        var res=num.Where(n=>n%2==0);

        foreach(var item in res)
        {
            Console.WriteLine(item);
        }
    }
}