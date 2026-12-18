using System;

// Custom Exception Class
class InsufficientBalanceException : Exception // cutom exception class is created and :Exception is used to import properties from built in exception class and 
                                               //"We use : Exception to inherit the built-in Exception class so that our custom exception gets its properties

{
    public InsufficientBalanceException(string message) 
        : base(message) // base(message) to pass the custom error message to the parent Exception constructor."
    {
    }
}

class Bank
{
    public static void Withdraw(int balance, int amount)
    {
        if (amount > balance)
        {
            throw new InsufficientBalanceException(
                "Insufficient Balance!"
            );
        }

        Console.WriteLine("Withdrawal Successful");
    }
}

class Program
{
    static void Main()
    {
        try
        {
            Bank.Withdraw(5000, 10000);
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}