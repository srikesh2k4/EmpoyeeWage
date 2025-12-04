using EmployeeWage.Interfaces;
using EmployeeWage.Models;
namespace EmployeeWage.Services;

public class EmployeeWageService:IEmployeeWageService
{
    private const int IS_PART_TIME = 1;
    private const int IS_FULL_TIME = 2;
    
    private readonly List<Company> companies;
    private readonly Dictionary<string, Company> companyMap;
    private readonly Random random;
    
    public EmployeeWageService()
    {
        companies = new List<Company>();
        companyMap = new Dictionary<string, Company>();
        random = new Random();
    }
    public void AddCompany(string name, int rate, int days, int maxHours)
    {
        var company = new Company(name, rate, days, maxHours);
        companies.Add(company);
        companyMap[name] = company;
    }
    public void ComputeWages()
    {
        foreach (var company in companies)
        {
            int totalHours = ComputeCompanyWage(company);
            company.TotalWage = totalHours * company.RatePerHour;

            Console.WriteLine(company);
        }
    }
    private int ComputeCompanyWage(Company company)
    {
        int totalHours = 0;
        int workingDays = 0;

        while (totalHours <= company.MaxHours &&
               workingDays < company.WorkingDays)
        {
            workingDays++;
            int empCheck = random.Next(0, 3);

            int hours = empCheck switch
            {
                IS_PART_TIME => 4,
                IS_FULL_TIME => 8,
                _ => 0
            };

            totalHours += hours;

            Console.WriteLine($"Day {workingDays}: Employee Hours = {hours}");
        }

        return totalHours;
    }
    public int GetTotalWage(string companyName)
    {
        return companyMap[companyName].TotalWage;
    }
}