using System;

namespace ContractorProject
{
    // Base class for a contractor
    public class Contractor
    {
        // private fields
        private string name;
        private int number;
        private DateTime startDate;

        // default constructor
        public Contractor()
        {
            name = "";
            number = 0;
            startDate = DateTime.Now;
        }

        // constructor with all the info
        public Contractor(string name, int number, DateTime startDate)
        {
            this.name = name;
            this.number = number;
            this.startDate = startDate;
        }

        // accessors (getters)
        public string GetName()
        {
            return name;
        }

        public int GetNumber()
        {
            return number;
        }

        public DateTime GetStartDate()
        {
            return startDate;
        }

        // mutators (setters)
        public void SetName(string name)
        {
            this.name = name;
        }

        public void SetNumber(int number)
        {
            this.number = number;
        }

        public void SetStartDate(DateTime startDate)
        {
            this.startDate = startDate;
        }
    }
}
