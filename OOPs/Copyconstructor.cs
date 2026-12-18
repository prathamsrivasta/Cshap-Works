using System;

class Student
{
    public string name;
    public int age;

    // Constructor 
    public Student(string n, int a) // it is a parameterise constructor
    {
        name = n;
        age = a;
    }

     public Student(Student obj) // it is a Copy constructor
    {
        name = obj.name; // Existing object ka name copy.
        age = obj.age;
    }
}

class Program
{
    static void Main()
    {
        // Dono ke andar same data hai, lekin dono separate objects hain.

       Student s1 = new Student("Rahul", 23); // New object create ho raha hai.
       Student s2 = new  Student(s1); //Existing object pass ho raha hai. and Copy constructor execute ho raha hai.

        Console.WriteLine(s1.name);
        Console.WriteLine(s1.age);

        Console.WriteLine(s2.name);
        Console.WriteLine(s2.age);
    }
}