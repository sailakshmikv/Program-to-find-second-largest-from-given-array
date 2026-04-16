using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program_to_find_second_largest_from_given_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Input array
            int[] arr = { 10, 20, 5, 8, 20, 15 };

            // Step 2: Initialize variables
            int largest = int.MinValue;
            int secondLargest = int.MinValue;

            // Step 3: Loop through array
            foreach (int num in arr)
            {
                // If current number is greater than largest
                if (num > largest)
                {
                    secondLargest = largest; // update second largest
                    largest = num;           // update largest
                }
                // If number is between largest and secondLargest
                else if (num > secondLargest && num != largest)
                {
                    secondLargest = num;
                }
            }

            // Step 4: Print result
            Console.WriteLine("Second Largest Element: " + secondLargest);
        }
    }
}
