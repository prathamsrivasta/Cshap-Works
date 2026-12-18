using System;

interface Animal
{
    void Sound();
     void Eat();
    
}

class Dog : Animal
{
    public  void Sound() // here i am not using override keyword because interface ke method ko class implement kar rahi hai, parent class ke virtual method ko override nahi.
    {
        Console.WriteLine("Dog barks");
    }

    public void Eat()
    {
        
        Console.WriteLine("Animal is eating");
    
    }
}

class Program
{
    static void Main()
    {
        Dog d = new Dog();

        d.Sound();
        d.Eat();
    }
}