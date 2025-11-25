using System;


public abstract class Customer
{
    public abstract void Print();
}

public class program : Customer
{
    public override void Print()
    {
        Console.WriteLine("Print Method");
    }


    public static void Main()
    {
        Customer cust = new program();
        cust.Print();

    }

}



