using System;

namespace EmployeeWage
{
    public class EmpWageBuilderObject
    {
        public const int IS_PART_TIME = 1;
        public const int IS_FULL_TIME = 2;
        
        private string company;
        private int numOfWorkingDays;
        private int empRatePerHour;
        private int maxHoursPerMonth;
        private int totalEmpWage;

        public EmpWageBuilderObject(string company,int empRatePerHour,int numOfWorkingDays,int maxHoursPerMonth)
        {
            this.company = company;
            this.empRatePerHour = empRatePerHour;
            this.numOfWorkingDays = numOfWorkingDays;
            this.maxHoursPerMonth = maxHoursPerMonth;

        }

        public void ComputeEmpWage()
        {
            int empHrs = 0, totalEmpHrs = 0, totalWorkingDays = 0;
            Random random = new Random();
            while (totalEmpHrs <= this.maxHoursPerMonth && totalWorkingDays < this.numOfWorkingDays)
            {
                totalWorkingDays++;
                int empCheck = random.Next(0, 3);
                switch (empCheck)
                {
                    case IS_PART_TIME:
                        empHrs = 4;
                        break;
                    case IS_FULL_TIME:
                        empHrs = 8;
                        break;
                    default:
                        empHrs = 0;
                        break;
                }

                totalEmpHrs += empHrs;
                Console.WriteLine("Days "+ totalWorkingDays+ " emp hrs "+ empHrs);
            }

            totalEmpWage = totalEmpHrs * this.empRatePerHour;
            Console.WriteLine("Total emp wage for company : "+ company +" is "+ totalEmpWage);
        }

        public string toString()
        {
            return "Total emp Wage for company : " + this.company + " is " + this.totalEmpWage;
        }
    }
    public class Program
    {
        public static void Main()
        {
            EmpWageBuilderObject dMart = new EmpWageBuilderObject("Damrt", 20, 2, 10);
            EmpWageBuilderObject reliance = new EmpWageBuilderObject("Reliance", 10, 4, 20);
            dMart.ComputeEmpWage();
            Console.WriteLine(dMart.toString());
            reliance.ComputeEmpWage();
            Console.WriteLine(reliance.toString());
        }
    }
}