
using System;

class Program
{
    static void Main(string[] args)
    {
        BudgetData.InitializeData();

        Console.WriteLine("Testing Monthly Budget Data");
        Console.WriteLine("---------------------------");

        // Test 1: Check all months
        for (int i = 0; i < 12; i++)
        {
            Console.WriteLine(
                $"{BudgetData.months[i]} | " +
                $"Limit: {BudgetData.limits[i]} | " +
                $"Expenses: {BudgetData.expenses[i]}"
            );
        }

        // Test 2: Calculate Balance
        BudgetData.expenses[0] = 1200;

        Console.WriteLine("\nBalance Test:");
        Console.WriteLine(
            "January Balance: " +
            BudgetData.CalculateBalance(1)
        );

        // Test 3: Invalid Month
        Console.WriteLine("\nInvalid Month Test:");

        try
        {
            BudgetData.CalculateBalance(13);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Invalid month rejected successfully.");
        }

        // Test 4: Shared Data
        Console.WriteLine("\nShared Data Test:");
        BudgetData.expenses[1] = 2000;

        Console.WriteLine(
            "February Balance: " +
            BudgetData.CalculateBalance(2)
        );
    }
}
