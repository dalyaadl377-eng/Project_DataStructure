
using System;
using MothlyBudgetManagement;

namespace MothlyBudgetManagement.Operations
{
    internal class ExpenseManager
    {
        public static void expense(int month, double amount)
        {
            if (month < 1 || month > 12)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(month),
                    "Month must be between 1 and 12."
                );
            }
            if (amount <= 0)
            {
                throw new ArgumentException(
                    "Expense amount must be positive."
                );
            }
            int index = month - 1;
            BudgetData.expenses[index] += (decimal)amount;
            Console.WriteLine("Month: " + BudgetData.months[index]);
            Console.WriteLine("Total Expenses: " + BudgetData.expenses[index]);
            Console.WriteLine("Remaining Balance: " + BudgetData.CalculateBalance(month));
        }
    }
}
