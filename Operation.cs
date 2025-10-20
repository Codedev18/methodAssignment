using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace methodAssignment
{
    internal class Operation
    {
        // Method that takes two integers, performs math on the first, and displays both results
        public void Calculate(int x, int y)
        {
            // Perform math operation on the first parameter (multiply by 2)
            int result = x * 2;

            // Display the result of the math operation
            Console.WriteLine($"Math result: {result}");

            // Display the second parameter as received
            Console.WriteLine($"Second number: {y}");
        }
    }
}
