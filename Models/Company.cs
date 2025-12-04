namespace EmployeeWage.Models;

public class Company
{
    public string CompanyName { get; set; }
    public int WorkingDays { get; set; }
    public int RatePerHour { get; set; }
    public int MaxHours { get; set; }
    public int TotalWage { get; set; }
    public Company(string name, int rate, int days, int maxHours)
    {
        CompanyName = name;
        RatePerHour = rate;
        WorkingDays = days;
        MaxHours = maxHours;
        TotalWage = 0;
    }
    public override string ToString()
    {
        return $"Total Wage for {CompanyName} = {TotalWage}";
    }

}