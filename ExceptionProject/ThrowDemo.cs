using System;

namespace ExceptionProject
{
    public class DivideByOddNoException : ApplicationException
    {
        public override string Message
        {
            get
            {
                return "Attempted to divide by odd number.";
            }
        }
    }

    
    public class ThrowDemo
    {
        static void Main()
        {
            Console.WriteLine("Enter 1st number: ");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter 2nd number: ");
            int y = int.Parse(Console.ReadLine());
            if (y % 2 > 0)
            {
                //throw new ApplicationException("Divisor value cannot be odd number.");
                throw new MyNsp.DivideByOddNoException();
            }
            int z = x / y;
            Console.WriteLine("The result is: " + z);
            Console.WriteLine("End of the Program");
        }
    }
}
