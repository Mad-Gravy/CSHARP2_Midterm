using System;

namespace Eliza
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("My name is Eliza, and I'm here to help.");

            while (true)
            {
                // Deliver instructions and prompt for user input
                Console.WriteLine();
                Console.WriteLine("What's on your mind today?");
                Console.WriteLine("(Type 'quit' to exit)");

                string clientStatement = Console.ReadLine().ToLower();

                // Exit condition
                if (clientStatement == "quit")
                {
                    Console.WriteLine("Goodbye. Take care!");
                    break;
                }

                // Create response
                string response = CreateElizaResponse(clientStatement);

                // Deliver response
                Console.WriteLine(response);
            }
        }

        public static string CreateElizaResponse(string clientStatement)
        {
            if (clientStatement.Contains("my"))
            {
                int indexOfMy = clientStatement.IndexOf("my");  // Find the index of 'my' in the client statement
                string noun = clientStatement.Substring(indexOfMy + 3); // store the noun that starts 3 characters after IndexOf 'my'
                return "Tell me more about your " + noun;  // Deliver ambiguous response
            }
            else if (clientStatement.Contains("love") || clientStatement.Contains("hate"))
            {
                return "You have strong feelings about that!"; // Deliver ambiguous response
            }
            else
            {
                return "Tell me more";  // Deliver ambiguous response
            }
        }
    }
}
