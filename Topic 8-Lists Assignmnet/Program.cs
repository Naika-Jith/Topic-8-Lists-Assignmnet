using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topic_8_Lists_Assignmnet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //INTRO
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("Welcome to the Lists Assignment! Please follow the instructions and enter the requested information. Thanks!");
            Console.WriteLine();

            Console.Write("Hey user, please enter your name: ");
            string name = Console.ReadLine();

            Console.WriteLine();
            Console.WriteLine("Hey " + name + "!");
            Console.WriteLine();

            Console.WriteLine("Press ENTER to continue...");
            Console.ReadLine();
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;



            Random rand = new Random();

            // PROGRAMMING ASSIGNMENT 1 – READING IN COLOURS

            Console.WriteLine("=== Programming Assignment 1 – Reading in Colors ===");
            Console.WriteLine();

            List<string> colors = new List<string>();

            // Read in 5 colors using a for loop
            for (int i = 0; i < 5; i++)
            {
                Console.Write("Enter a color: ");
                colors.Add(Console.ReadLine());
            }

            // Print all elements on one line separated by commas
            Console.WriteLine("\nAll colors entered:");
            for (int i = 0; i < colors.Count; i++)
            {
                Console.Write(colors[i]);
                if (i < colors.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            // Generate random number and print random colour
            int randomIndex = rand.Next(0, colors.Count);
            Console.WriteLine("\nRandomly selected color: " + colors[randomIndex]);



            // PROGRAMMING ASSIGNMENT 2 – RANDOM NUMBERS
       
            Console.WriteLine("\n\n=== Programming Assignment 2 – Random Numbers ===");
            Console.WriteLine();

            List<int> numbers = new List<int>();

            // Ask how many numbers
            Console.Write("How many numbers would you like? ");
            int amount = int.Parse(Console.ReadLine());

            // Ask for minimum and maximum
            Console.Write("Enter minimum value: ");
            int min = int.Parse(Console.ReadLine());

            Console.Write("Enter maximum value: ");
            int max = int.Parse(Console.ReadLine());

            // Fill list with random numbers (inclusive range)
            for (int i = 0; i < amount; i++)
            {
                numbers.Add(rand.Next(min, max + 1));
            }

            // 1. Print the list
            Console.WriteLine("\n1. List of random numbers:");
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i] + " ");
            }

            // 2. Count occurrences of a number
            Console.Write("\n\n2. Enter a number to count: ");
            int countNumber = int.Parse(Console.ReadLine());

            int count = 0;
            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers[i] == countNumber)
                {
                    count++;
                }
            }

            Console.WriteLine("The number {0} appeared {1} time(s) in the list.", countNumber, count);

            // 3. Replace all occurrences with zero
            Console.Write("\n3. Enter a number to replace with zero: ");
            int replaceNumber = int.Parse(Console.ReadLine());

            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers[i] == replaceNumber)
                {
                    numbers[i] = 0;
                }
            }

            // 4. Print updated list
            Console.WriteLine("\n4. List after replacement:");
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i] + " ");
            }

            // 5. Reset all values to zero
            for (int i = 0; i < numbers.Count; i++)
            {
                numbers[i] = 0;
            }

            // 6. Print list of zeros
            Console.WriteLine("\n\n5 & 6. List after resetting all values to zero:");
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i] + " ");
            }

            // 7. Fill list again with new random numbers
            for (int i = 0; i < numbers.Count; i++)
            {
                numbers[i] = rand.Next(min, max + 1);
            }

            // 8. Print final list
            Console.WriteLine("\n\n7 & 8. List after refilling with new random numbers:");
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i] + " ");
            }

            Console.WriteLine("\n\nPress any key to exit...");
            Console.ReadKey();

        }
    }
}
