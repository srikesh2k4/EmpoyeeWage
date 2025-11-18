using System;

namespace EmployeeWage
{
public class Program
{
    
    public static void Main()
    {
        int IS_FULL_TIME = 1;
        Random random = new Random();
        int empCheck = random.Next(0,2);
        if (empCheck == IS_FULL_TIME)
        {
            Console.WriteLine("Employee is present");
        }
        else
        {
            Console.WriteLine("Employee is not present");
        }
    }
}
}