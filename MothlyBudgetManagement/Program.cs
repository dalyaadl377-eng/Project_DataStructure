
using System;

class Program
{
    static void Main(string[] args)
    {
        BudgetData.InitializeData();

        Console.WriteLine("Testing Monthly Budget Data");
        Console.WriteLine("---------------------------");

       
        for (int i = 0; i < 12; i++)
        {
            Console.WriteLine(
                $"{BudgetData.months[i]} | " +
                $"Limit: {BudgetData.limits[i]} | " +
                $"Expenses: {BudgetData.expenses[i]}"
            );
        }

        
        BudgetData.expenses[0] = 1200;

        Console.WriteLine("\nBalance Test:");
        Console.WriteLine(
            "January Balance: " +
            BudgetData.CalculateBalance(1)
        );

        
        Console.WriteLine("\nInvalid Month Test:");

        try
        {
            BudgetData.CalculateBalance(13);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Invalid month rejected successfully.");
        }

        Console.WriteLine("\nShared Data Test:");
        BudgetData.expenses[1] = 2000;

        Console.WriteLine(
            "February Balance: " +
            BudgetData.CalculateBalance(2)
        );
    }

    static void firstOverrun()
    {
        for (int i = 0; i < 12; i++)
        {
            if (BudgetData.expenses[i] > BudgetData.limits[i])
            {
                Console.WriteLine(
                    "First Overrun Month: " + BudgetData.months[i]
                );

                return;
            }
        }

        Console.WriteLine("No Overrun Found");
    }
}
