//using System;

//namespace ExceptionProject
//{
//    public class FinallyDemo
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
//            catch (Exception ex)
//            {
//                Console.WriteLine(ex.Message);
//            }
//            finally
//            {
//                Console.WriteLine("Finally block is executed.");
//            }
//            Console.WriteLine("End of the Program");
//        }
//    }
//}
