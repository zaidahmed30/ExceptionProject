//using System;

//namespace ExceptionProject
//{
//    public class TryCatchDemo
//    {
//        static void Main()
//        {
//            try
//            {
//                Console.WriteLine("Enter 1st number: ");
//                int x = int.Parse(Console.ReadLine());
//                Console.WriteLine("Enter 2nd number: ");
//                int y = int.Parse(Console.ReadLine());
//                int z = x / y;
//                Console.WriteLine("The result is: " + z);
//            }
//            catch(DivideByZeroException ex1)
//            {
//                Console.WriteLine("Error: Division by zero is not allowed."); //User defined message.
//                Console.WriteLine(ex1.Message); //Predefined message.
//            }
//            catch (FormatException ex2)
//            {
//                Console.WriteLine("Error: Invalid input format. Please enter numeric values."); //User defined message.
//                Console.WriteLine(ex2.Message); //Predefined message.
//            }
//            catch(Exception ex)
//            {
//                Console.WriteLine(ex.Message);
//            }

//            Console.WriteLine("End of the Program");
//        }
//    }
//}
