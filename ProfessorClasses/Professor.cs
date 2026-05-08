using System;

namespace ProfessorClasses
{
    public class Professor
    {
        private string LNumber;
        private string FirstName;
        private string LastName;
        private string Department;


        // Default Constructor
        public Professor() { } 


        // Full Constructor
        public Professor(string lNumber, string firstName, string lastName, string department) 
        {
            LNumber = lNumber;
            FirstName = firstName;
            LastName = lastName;
            Department = department;
        }


        // Getters and Setters with validation for LNumber
        public string lNumber
        {
            get { return LNumber; }
            set
            {
                if (value.Length == 9)
                {
                    LNumber = value;
                }
                else
                {
                    throw new ArgumentException("LNumber must be 9 characters long.");
                }
            }
        }

        public string firstName
        {
            get { return FirstName; }
            set { FirstName = value; }
        }

        public string lastName
        {
            get { return LastName; }
            set { LastName = value; }
        }

        public string department
        {
            get { return Department; }
            set { Department = value; }
        }


        // ToString Method
        public override string ToString()
        {
            return $"Professor: {FirstName} {LastName}, LNumber: {LNumber}, Department: {Department}";
        }
    }
}

// ALL DONE!
