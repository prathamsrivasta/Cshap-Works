using System;

class Typecasting
{
    static void Main()
    {
        // implicit typecasting

        // int num=10;
        // double res=num;
        // Console.WriteLine(res);

        // explicit typecasting
        // double d=10.90;
        // int i=(int)d;
        // Console.WriteLine(i);

        // convert class
        // string str="100";
        // int res=Convert.ToInt32(str); // converting string to int
        // Console.WriteLine(res);

        //Parse method
        // string str1="200";
        // int res1=int.Parse(str1); // converting string to int
        // Console.WriteLine(res1);

        //TryParse method

        Console.WriteLine("Enter your number:");
        String str1=Console.ReadLine();

        bool isValid=int.TryParse(str1, out int result); // checking if the string can be converted to int

        if (isValid)
        {
            Console.WriteLine("The number is: " + result);
        }
        else
        {
            Console.WriteLine("Invalid input");
        }
    }
}