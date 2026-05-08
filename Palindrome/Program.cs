using System;
using System.Collections.Generic;

namespace Palindromes
{
    class Program
    {
        static void Main(string[] args)
        {
            string userInput = "";  // Initialize an empty string to store user input

            Console.WriteLine("GO HANG A SALAMI!");  // Deliver entertaining introduction and instructions
            Console.WriteLine("I'M A LASAGNA HOG!");
            Console.WriteLine("Who doesn't love palindromes? Surely not you, right?");
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("Enter a word or phrase to check if it's a palindrome:");

            userInput = Console.ReadLine();  // Store user input in the variable

            Console.WriteLine($"You entered: {userInput}");  // Echo the user input back to the console

            string normalizedInput = NormalizeInput(userInput);  // Normalize the input by removing non-letter characters and converting to lowercase

            Console.WriteLine($"Cleaned up version: {normalizedInput}");  // Display the cleaned-up version of the input for clarity
            Console.WriteLine("--------------------------------------------------------");

            Console.WriteLine(PalindromeResult(IsPalindrome(normalizedInput)));  // Check if the normalized input is a palindrome and display the result
        }

        static string NormalizeInput(string input)
        {
            string normalized = ""; // Initialize an empty string to store the normalized version

            foreach (char c in input) // Loop through each character and keep only ltters
            {
                if (char.IsLetter(c))
                {
                    normalized += char.ToLower(c);  // Append only lowercase letters to the string
                }
            }

            return normalized;  // Return the normalized string
        }

        static bool IsPalindrome(string input)
        {
            // Initialize a stack and a queue to store characters from the input string
            Stack<char> stack = new Stack<char>();
            Queue<char> queue = new Queue<char>();

            // Use a stack and queue to create a reversed version of the input
            foreach (char c in input)
            {
                stack.Push(c);
                queue.Enqueue(c);
            }

            // While there's still letters, compare top of stack and front of queue
            while (stack.Count > 0)
            {
                char stackChar = stack.Pop();
                char queueChar = queue.Dequeue();

                // If the characters don't match, it's not a palindrome
                if (stackChar != queueChar)
                {
                    return false;
                }
            }

            return true; // Otherwise, THEY DO! It's a palindrome!
        }

        static string PalindromeResult(bool isPalindrome)
        {
            if (isPalindrome)
            {
                return "Nicely done! That's a palindrome! The letters read the same forwards and backwards!";
            }
            else
            {
                return "Oooof... that's not a palindrome. Try something like 'racecar' or 'kayak!";
            }
        }
    }
}
