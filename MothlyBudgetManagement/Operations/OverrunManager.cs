using System;
using MothlyBudgetManagement;

namespace MothlyBudgetManagement.Operations
{
    internal class OverrunManager
    {
        public static void firstOverrun()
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
}
