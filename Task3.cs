using System;

namespace KamustaMundoApp
{
    class Task3
    {
        static void Main(string[] args)
        {
            // Declare and initialize the array
            int[] numbers = { 3, 7, 12, 19, 21, 25, 30 };

            // Display the array to the user
            Console.WriteLine("Available numbers in the list:");
            Console.WriteLine(string.Join(", ", numbers));
            Console.WriteLine();

            // Ask the user for input
            Console.Write("Enter a number to search for: ");
            string input = Console.ReadLine();

            // Validate and parse the input
            if (int.TryParse(input, out int targetNumber))
            {
                bool found = false;

                // Use a for loop to search through the array
                for (int i = 0; i < numbers.Length; i++)
                {
                    // Compare the user input to each element
                    if (numbers[i] == targetNumber)
                    {
                        // If a match is found, display the position and break
                        Console.WriteLine($"Number found at position {i}!");
                        found = true;
                        break;
                    }
                }

                // If the loop completes without finding the number
                if (!found)
                {
                    Console.WriteLine("Number not found in the list.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
