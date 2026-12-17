
using System;
using MothlyBudgetManagement;
using MothlyBudgetManagement.Operations;

class Program
{
    static void Main(string[] args)
    {
        BudgetData.InitializeData();

        int choice;

        do
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("   MONTHLY BUDGET MANAGEMENT");
            Console.WriteLine("================================");
            Console.WriteLine("1. Record an Expense");
            Console.WriteLine("2. Find First Overrun");
            Console.WriteLine("3. Calculate Balance Range");
            Console.WriteLine("4. Display All Months");
            Console.WriteLine("5. Exit");
            Console.WriteLine("================================");

            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input! Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    RecordExpense();
                    break;

                case 2:
                    OverrunManager.firstOverrun();
                    break;

                case 3:
                    CalculateRange();
                    break;

                case 4:
                    DisplayAllMonths();
                    break;

                case 5:
                    Console.WriteLine("Thank you for using Monthly Budget Management!");
                    break;

                default:
                    Console.WriteLine("Invalid choice! Please choose from 1 to 5.");
                    break;
            }

        } while (choice != 5);
    }
    static void RecordExpense()
    {
        Console.Write("Enter month number (1-12): ");

        if (!int.TryParse(Console.ReadLine(), out int month))
        {
            Console.WriteLine("Invalid month input!");
            return;
        }

        Console.Write("Enter expense amount: ");

        if (!double.TryParse(Console.ReadLine(), out double amount))
        {
            Console.WriteLine("Invalid amount!");
            return;
        }

        try
        {
            ExpenseManager.expense(month, amount);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }


    static void CalculateRange()
    {
        Console.Write("Enter first month (1-12): ");

        if (!int.TryParse(Console.ReadLine(), out int firstMonth))
        {
            Console.WriteLine("Invalid month input!");
            return;
        }

        Console.Write("Enter last month (1-12): ");

        if (!int.TryParse(Console.ReadLine(), out int lastMonth))
        {
            Console.WriteLine("Invalid month input!");
            return;
        }

        try
        {
            BalanceRangeManager.balanceRange(firstMonth, lastMonth);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void DisplayAllMonths()
    {
        Console.WriteLine("\nMONTHLY BUDGET DETAILS");
        Console.WriteLine("---------------------------------------------");

        for (int i = 0; i < 12; i++)
        {
            decimal balance = BudgetData.CalculateBalance(i + 1);

            Console.WriteLine("Month: " + BudgetData.months[i]);
            Console.WriteLine("Budget Limit: " + BudgetData.limits[i]);
            Console.WriteLine("Total Expenses: " + BudgetData.expenses[i]);
            Console.WriteLine("Remaining Balance: " + balance);
            Console.WriteLine("---------------------------------------------");
        }
    }
}
