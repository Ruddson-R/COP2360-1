using System;

namespace ContractorProject
{
    // Subcontractor inherits from Contractor
    public class Subcontractor : Contractor
    {
        private int shift;        // 1 = day, 2 = night
        private double hourlyPayRate;

        // default constructor
        public Subcontractor() : base()
        {
            shift = 1;
            hourlyPayRate = 0.0;
        }

        // full constructor, sends the contractor info up to the base class
        public Subcontractor(string name, int number, DateTime startDate, int shift, double hourlyPayRate)
            : base(name, number, startDate)
        {
            this.shift = shift;
            this.hourlyPayRate = hourlyPayRate;
        }

        // accessors
        public int GetShift()
        {
            return shift;
        }

        public double GetHourlyPayRate()
        {
            return hourlyPayRate;
        }

        // returns "Day" or "Night" so it looks better when we print it
        public string GetShiftName()
        {
            if (shift == 2)
            {
                return "Night";
            }
            return "Day";
        }

        // computes pay for the hours worked
        // night shift (2) gets a 3% shift differential
        public float ComputePay(double hoursWorked)
        {
            double pay = hoursWorked * hourlyPayRate;

            if (shift == 2)
            {
                pay = pay * 1.03;
            }

            return (float)pay;
        }

        // prints all the subcontractor info on one line
        public override string ToString()
        {
            return "#" + GetNumber() + " " + GetName()
                + " | Started: " + GetStartDate().ToShortDateString()
                + " | Shift: " + GetShiftName()
                + " | Rate: " + hourlyPayRate.ToString("C") + "/hr";
        }
    }
}
