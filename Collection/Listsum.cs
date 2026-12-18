using System;
using System.Collections.Generic;

class Program()
{
    static void Main()
    {
        List<int> num = new List<int>();
        num.Add(10);
        num.Add(20);
        num.Add(30);
        num.Add(40);
        num.Add(50);
        num.Add(60);
        num.Add(70);
        num.Add(80);
        num.Add(90);
        num.Add(100);

        int sum=0;

        foreach (var item in num)
        {
            sum+=item;
        }

        Console.WriteLine(sum);

    }
}