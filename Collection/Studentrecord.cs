using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        SortedList<int,string> student=new SortedList<int,string>();
        student.Add(103, "Rahul");
        student.Add(102, "Jane");
        student.Add(104, "Zane");
        student.Add(101, "Rohit");


        Console.WriteLine("Sorted Record");

        foreach(var item in student)
        {
            Console.WriteLine(item.Key + " : " + item.Value);
        }
       
    }
}