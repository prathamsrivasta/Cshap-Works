using System;

class Bankaccount
{
    private int balance=1000;

    public void deposite(int amount)
    {
        balance=balance+amount;
    }

    public void display()
    {
        Console.WriteLine(balance);
    }
}

class Program
{
    static void Main()
    {
        Bankaccount obj = new Bankaccount();

        obj.deposite(500);
        obj.display();
        // obj.balance=100; // we find error Bankaccount.balance' is inaccessible due to its protection level
        // obj.display();

    }
}