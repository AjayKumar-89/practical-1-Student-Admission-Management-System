using System;

namespace StudentAdmissionManagement
{
    // Student Class 
    class Student
    {
        // Private Data Members 
        private int studentId;
        private string studentName;
        private int age;
        private string course;

        // Constructor 
        public Student(int id, string name, int age, string course)
        {
            studentId = id;
            studentName = name;
            this.age = age;
            this.course = course;
        }

        // Method to Display Student Details 
        public void DisplayDetails()
        {
            Console.WriteLine("----- Student Admission Details -----");
            Console.WriteLine("Student ID   : " + studentId);
            Console.WriteLine("Student Name : " + studentName);
            Console.WriteLine("Age          : " + age);
            Console.WriteLine("Course       : " + course);
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Creating Objects
            Student s1 = new Student(161, "Ajay Kumar", 20, "CE");
            Student s2 = new Student(102, "Aman kumar", 21, "B.Tech");

            // Display Details 
            s1.DisplayDetails();
            s2.DisplayDetails();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}