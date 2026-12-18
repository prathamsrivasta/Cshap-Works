using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // HashSet<int> num=new HashSet<int>();

        // num.Add(10);
        // num.Add(30);
        // num.Add(20);
        // num.Add(25);
        // // num.Add(25); // it does not store duplicate value
        
        // num.Remove(30);


        // foreach(object item in num)
        // {
        //     Console.WriteLine(item);
        // }
        
        // Console.WriteLine(num.Count);

        HashSet<int> a = new HashSet<int> {1,2,3,4};
        HashSet<int> b = new HashSet<int> {3,4,5,6};

        // a.UnionWith(b); // 	Combines two HashSets.
        // a.IntersectWith(b); // Keeps common elements
        // a.ExceptWith(b); //Removes elements present in another collection


        foreach(object item in a)
        {
            Console.WriteLine(item);
        }

        // Console.WriteLine(a.IsSubsetOf(b)); // Checks if all elements exist in another set
        // Console.WriteLine(a.IsSupersetOf(b)); //Checks if another set's elements exist in this set


    }
}
