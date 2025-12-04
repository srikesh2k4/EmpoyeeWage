using System;
using EmployeeWage.Services;
namespace EmployeeWage
{

    public class Program
    {
        public static void Main()
        {
            var wageService = new EmployeeWageService();

            wageService.AddCompany("Dmart", 20, 2, 10);
            wageService.AddCompany("Reliance", 10, 4, 20);

            wageService.ComputeWages();

            Console.WriteLine($"Wage for Dmart = {wageService.GetTotalWage("Dmart")}");
        }
    }
}