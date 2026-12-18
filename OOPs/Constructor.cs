using System;

class Student
{
    public string name;
    public int age;

    // Constructor 
    public Student(string n, int a) // it is a parameterise constructor
                                    // - Parameters (n, a) = Data receive karte hain.
                                    // - Class variables (name, age) = Data store karte hain.
                                    //Kyunki constructor ko jo values milti hain, unhe humein class ke variables mein store karna hota hai.
    {
        name = n;
        age = a;
    }
}

class Program
{
    static void Main()
    {
       Student s1 = new Student("Rahul", 23);

        Console.WriteLine(s1.name);
        Console.WriteLine(s1.age);
    }
}