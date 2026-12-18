using System;

class Findmethod
{
    static void Main()
    {
        int[] arr = {20,40,10,30,50};
       
       //Find() method is used to find the first element in an array that matches a specified condition
        // int result =Array.Find(arr,x=>x>20);
        // Console.WriteLine(result);

        int[] result = Array.FindAll(arr,x=>x>20); // FindAll() method is used to find all elements in an array that match a specified condition and result is stored in an array
        
        foreach(int i in result)
        {
            Console.WriteLine(i);
        }
    }
}