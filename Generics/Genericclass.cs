using System;

class Student<T1,T2> //using parameters
{
    public T1 data;
    public T2 data2;

    public void Display()
    {
        Console.WriteLine(data);
        Console.WriteLine(data2);

    }
}

class Program
{
    static void Main()
    {
        Student<int,string> s1 = new Student<int,string>();
        s1.data = 101;
        s1.data2="Shubh";
        s1.Display();

        Student<int,string> s2 = new Student<int,string>();
        s2.data = 102;
        s2.data2 = "Pratham";
        s2.Display();
    }
}