using System;
using System.Collections.Generic;

namespace ContractorProject
{
    class Program
    {
        static void Main(string[] args)
        {
            // list to hold however many subcontractors the user makes
            List<Subcontractor> subcontractors = new List<Subcontractor>();
            string again = "y";

            Console.WriteLine("=== Subcontractor Pay Program ===");

            while (again.ToLower() == "y")
            {
                Console.WriteLine();

                Console.Write("Enter contractor name: ");
                string name = Console.ReadLine();

                Console.Write("Enter contractor number: ");
                int number;
                while (!int.TryParse(Console.ReadLine(), out number))
                {
                    Console.Write("Invalid number, try again: ");
                }

                Console.Write("Enter start date (MM/DD/YYYY): ");
                DateTime startDate;
                while (!DateTime.TryParse(Console.ReadLine(), out startDate))
                {
                    Console.Write("Invalid date, try again (MM/DD/YYYY): ");
                }

                Console.Write("Enter shift (1 = Day, 2 = Night): ");
                int shift;
                // only accept 1 or 2
                while (!int.TryParse(Console.ReadLine(), out shift) || (shift != 1 && shift != 2))
                {
                    Console.Write("Shift has to be 1 or 2, try again: ");
                }

                Console.Write("Enter hourly pay rate: ");
                double payRate;
                while (!double.TryParse(Console.ReadLine(), out payRate) || payRate < 0)
                {
                    Console.Write("Invalid pay rate, try again: ");
                }

                // make the object and add it to the list
                Subcontractor sub = new Subcontractor(name, number, startDate, shift, payRate);
                subcontractors.Add(sub);

                Console.Write("Enter hours worked this week: ");
                double hours;
                while (!double.TryParse(Console.ReadLine(), out hours) || hours < 0)
                {
                    Console.Write("Invalid hours, try again: ");
                }

                float pay = sub.ComputePay(hours);
                Console.WriteLine(sub.GetName() + " (" + sub.GetShiftName() + " shift) earned: " + pay.ToString("C"));

                Console.Write("\nAdd another subcontractor? (y/n): ");
                again = Console.ReadLine();
            }

            // print a summary of everyone that was entered
            Console.WriteLine("\n=== Summary ===");
            foreach (Subcontractor s in subcontractors)
            {
                Console.WriteLine(s.ToString());
            }

            Console.WriteLine("\nTotal subcontractors entered: " + subcontractors.Count);
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
