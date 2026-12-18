using System;

class Grandfather
{
    public void Land()
    {
        Console.WriteLine("I will gave my son a Huge Land to build House");
    }
}

class Father : Grandfather
{
    public void House()
    {
        Console.WriteLine("My father  gave me Land and i made a huge house now i will give it to my son");
    }
}
class Son : Father
{
    public void Live()
    {
        Console.WriteLine("My Father and Grandfather give me this House to live");
    }
}

class Program
{
    static void Main()
    {
        Son obj =new Son();
        obj.Land();
        obj.House();
        obj.Live();
    }
}