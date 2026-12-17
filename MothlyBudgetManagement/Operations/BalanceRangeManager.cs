using System;
using MothlyBudgetManagement;

namespace MothlyBudgetManagement.Operations
{
    internal class BalanceRangeManager
    {
        public static void balanceRange(int firstMonth, int lastMonth)
        {
            // Validate first month
            if (firstMonth < 1 || firstMonth > 12)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(firstMonth),
                    "First month must be between 1 and 12."
                );
            }

            // Validate last month
            if (lastMonth < 1 || lastMonth > 12)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(lastMonth),
                    "Last month must be between 1 and 12."
                );
            }

            // Validate range
            if (lastMonth < firstMonth)
            {
                throw new ArgumentException(
                    "Last month must be greater than or equal to first month."
                );
            }

            decimal totalBalance = 0;

            Console.WriteLine("Balance Range Results");
            Console.WriteLine("---------------------");

            // Loop through selected months
            for (int i = firstMonth - 1; i < lastMonth; i++)
            {
                decimal balance = BudgetData.CalculateBalance(i + 1);

                totalBalance += balance;

                Console.WriteLine(
                    BudgetData.months[i] + ": " + balance
                );
            }

            Console.WriteLine("---------------------");
            Console.WriteLine("Total Balance: " + totalBalance);
        }
    }
}
