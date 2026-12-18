using System;

class Function
{
    int a=30,b=20,c;

    void add()
    {
        c=a+b;
        Console.WriteLine("The sum of a and b is: " + c);
    }

    void sub()
    {
        c=a-b;
        Console.WriteLine("The subtraction of a and b is: " + c);
    }

    void multi()
    {
        c=a*b;
        Console.WriteLine("The multiply of a and b is: " + c);
    }

    void div()
    {
        c=a/b;
        Console.WriteLine("The division of a and b is: " + c);
    }

    static void Main()
    {
        Function obj=new Function();
        obj.add();
        obj.sub();
        obj.multi();
        obj.div();
    }
}