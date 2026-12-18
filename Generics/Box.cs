using System;

class Box<T>
{
    public T data; // T sirf data type ki jagha aayega

    public Box(T d)
    {
        data=d;
    }

    public void display()
    {
        Console.WriteLine(data);
    }
}

class Program
{
    static void Main()
    {
        Box<int> b= new Box<int>(102);        
        Box<string> b1= new Box<string>("Pratham");
        Box<double> b2= new Box<double>(89.67);

        b.display();
        b1.display();
        b2.display();

    }
}