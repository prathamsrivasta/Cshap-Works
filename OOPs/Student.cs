using System;


// basic class and object code
class Student
{
    public string name;
    public int age;
     public static string college = "JIMS"; //static variable

    public void display()
    {
        Console.WriteLine(name);
        Console.WriteLine(age);

    }
}

class Program
{
    static void Main()
    {
        Student s1=new Student();
        s1.name="Pratham";
        s1.age=23;
        Console.WriteLine(Student.college);


        s1.display();

        Student s2=new Student();
        s2.name="Jain";
        s2.age=25;
        Console.WriteLine(Student.college);


        s2.display();
    }
}