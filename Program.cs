using System;

namespace StructAssignment
{
    public struct Number
    {
        // Property to store a decimal amount
        public decimal Amount { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            //number object
            Number myNumber = new Number();

            // assign a decimal value to the amount property
            myNumber.Amount = 1111.11m;

            // output the value to the console
            Console.WriteLine("The amount is: " + myNumber.Amount);

            Console.ReadLine();
        }
    }
}
