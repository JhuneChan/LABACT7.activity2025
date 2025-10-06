using System;

namespace homoSapiens
{
    internal class Human
    {
        private string fname;
        private string lname;

        protected string FirstName => fname;
        protected string LastName => lname;

        protected Human(string firstName, string lastName)
        {
            fname = firstName;
            lname = lastName;
        }
    }

    class Student : Human
    {
        private double mark { get; set; }

        public Student(string firstName, string lastName) : base(firstName, lastName)
        {
            string name = firstName + " " + lastName;
        }

        public void grade_point_average()
        {
            double gpa;
            double totalMarks = 0;

            Console.WriteLine($"Student: {FirstName} {LastName}");
            Console.Write("Number of Subjects: ");
            int num = Convert.ToInt32(Console.ReadLine());
            while (num <= 0)
            {
                Console.Write("Number of subjects cannot be zero or negative. Please enter again: ");
                num = Convert.ToInt32(Console.ReadLine());
            }
      

            for (int i = 0; i < num; i++)
            {
                Console.Write("Subject: ");
                string subject = Console.ReadLine();
                Console.Write("Grade: ");
                double subjectMark = Convert.ToDouble(Console.ReadLine());
                while (subjectMark < 0 || subjectMark > 100)
                {
                    Console.Write("Invalid grade. Please enter a grade between 0 and 100: ");
                    subjectMark = Convert.ToDouble(Console.ReadLine());
                }
                totalMarks += subjectMark;
            }

            gpa = totalMarks / num;
            Console.Write("Grade Point Average: " + gpa);
        }

    }
    class Worker : Human
    {
        private double wage { get; set; }
        private double hours_worked { get; set; }

        public Worker(string firstName, string lastName) : base(firstName, lastName)
        {
            string name = firstName + " " + lastName;

        }
        public void calculatedHourlyWage()
        {
            double hourlyWage;
            Console.WriteLine($"Worker: {FirstName} {LastName}");
            Console.Write("Hours Worked: ");
            hours_worked = Convert.ToDouble(Console.ReadLine());
            while (hours_worked <= 0)
            {
                Console.Write("Hours worked cannot be zero or negative. Please enter again: ");
                hours_worked = Convert.ToDouble(Console.ReadLine());
            }
            Console.Write("Total Wage: ");
            wage = Convert.ToDouble(Console.ReadLine());
            while (wage < 0)
            {
                Console.Write("Wage cannot be negative. Please enter again: ");
                wage = Convert.ToDouble(Console.ReadLine());
            }
            hourlyWage = wage / hours_worked;
            Console.Write("Hourly Wage: " + hourlyWage);

        }

    }
    class Program
    {
        static void Main(string[] args)
        {
            string role;
            Console.Write("Enter First Name: ");
            string fname = Console.ReadLine();
            Console.Write("Enter Last Name: ");
            string lname = Console.ReadLine();

            Console.Write("Are you a student(S) or worker(W) or both (B)? ");
            role = Console.ReadLine().ToUpper();

            switch (role)
            {
                case "S":
                    Console.WriteLine(" ");
                    Student student = new Student(fname, lname);
                    student.grade_point_average();
                    break;
                case "W":
                    Console.WriteLine(" ");
                    Worker worker = new Worker(fname, lname);
                    worker.calculatedHourlyWage();
                    break;
                case "B":
                    Console.WriteLine(" ");
                    Student studentWorker = new Student(fname, lname);
                    studentWorker.grade_point_average();
                    Console.WriteLine(" ");
                    Worker workerStudent = new Worker(fname, lname);
                    workerStudent.calculatedHourlyWage();
                    break;
                default:
                    Console.WriteLine("Invalid Input ");
                    break;
            }
        }
    }
}