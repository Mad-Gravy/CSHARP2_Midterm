using System;

using ProfessorClasses;

namespace ProfessorTests
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Running Professor class tests...");

            TestConstructors();
            TestGettersAndSetters();

            Console.ReadLine();
        }

        static void TestConstructors()
        {
            Professor professor1 = new Professor();
            Professor professor2 = new Professor("L12345678", "John", "Doe", "Computer Science");

            Console.WriteLine("Testing default constructor:");
            Console.WriteLine("Default constructor.  Expecting default values. " + professor1.ToString());
            Console.WriteLine("Testing full constructor. Expected values for John Doe: " + professor2.ToString());
            Console.WriteLine();
        }

        static void TestGettersAndSetters()
        {
            Professor professor = new Professor();
            Console.WriteLine("Testing getters and setters:");
            professor.lNumber = "L12345678";
            professor.firstName = "John";
            professor.lastName = "Doe";
            professor.department = "Computer Science";

            Console.WriteLine("After setting values: " + professor.ToString());

            Console.WriteLine("Testing invalid LNumber:");
            Console.WriteLine("Setting LNumber to '12345678' (8 characters). Expecting an exception.");
            try
            {
                professor.lNumber = "12345678"; // This should throw an exception
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Caught expected exception: " + ex.Message);
            }
        }
    }
}
