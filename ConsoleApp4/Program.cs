using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("welcome to islam's carpet cleaning services\n");
            Console.WriteLine("The price of the small carpet is 25, and the price of the large carpet is 35.\n");
            Console.WriteLine("please enter the number of smail\n");

            string x = Console.ReadLine();
            float X = float.Parse(x);
            Console.WriteLine(" Please enter the number of large\n");

            string y = Console.ReadLine();
            float Y = float.Parse(y);

            Console.WriteLine($" Coast =  {(X * 25) + (Y * 35)} \n ");

            Console.WriteLine(" Their will be 6% tax rate \n");

            Console.WriteLine($"Total estimate = {(((X * 25) + (Y * 35)) * (6)) / (100) + ((X * 25) + (Y * 35))} \n ");
            Console.WriteLine("\n This estimate is valid for 30 days\n");

            //search


           /* Standard Numeric Format – Task(3)
1.Why does the output become $30.00 ?
The C format specifier means Currency. If the expression is written as { X + Y:C}, the program first calculates 10 + 20
= 30, then formats 30 as a currency value. Therefore, the output is $30.00.The two decimal places are part of the
currency formatting.
Important note about the code in the task
The image shows { X}
            + { Y: C}. That exact code does not calculate 30; it displays X and Y separately. To produce
$30.00, the expression should be { X + Y:C}.
2.What is the benefit of: C?
The :C specifier is useful when displaying money or prices. It formats a number as currency and adds the currency
symbol and decimal places.
3.Another example using a different specifier
int X = 1000;
            Console.WriteLine($"Number: {X:N}");
            Output screenshot / result:
Number: 1,000.00
Explanation: The N specifier means Number.It formats the number with thousands separators and two decimal
places, so 1000 is displayed as 1,000.00.
           
            */ 






        }
    }
}
