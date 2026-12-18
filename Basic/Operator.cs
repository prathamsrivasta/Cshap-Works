using System;

class Operator
{
    static void Main()
    {
        //post and pre increment and decrement operators
        
        // // Post increment
        // int a=10;
        // Console.WriteLine(a++); // prints 10 and then increments a to 11
        // Console.WriteLine(a);

        // // Pre increment
        // int b = 10;
        // Console.WriteLine(++b); // increments b to 11 and then prints 11
        // Console.WriteLine(b);

        // int a=10;
        // int b= a++ + a++ + a++;
        // Console.WriteLine(a); // here a is incremented three times, so it will be 13
        // Console.WriteLine(b); // here b is calculated as 10 + 11 + 12 = 33

        // int b= ++a + ++a + ++a;
        // Console.WriteLine(a); // here a is incremented three times, so it will be 13
        // Console.WriteLine(b); // here b is calculated as 11 + 12 + 13 = 36

        // ternery operator
        int a=30;
        int b=20;
        int c=15;

        // string result=(a>b)? "a is greater" : "b is greater";
        // Console.WriteLine(result);

        string result=(a>b && a>c)? "a is greater" : (b>c)? "b is greater" : "c is greater"; // here we are checking if a is greater than both b and c, if not then we check if b is greater than c, if not then c is greater
        Console.WriteLine(result);
    }
}