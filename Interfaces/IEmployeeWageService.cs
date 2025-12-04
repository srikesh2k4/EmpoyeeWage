namespace EmployeeWage.Interfaces;

public interface IEmployeeWageService
{
    void AddCompany(string company, int ratePerHour, int workingDays, int maxHours);
    void ComputeWages();
    int GetTotalWage(string companyName);
}