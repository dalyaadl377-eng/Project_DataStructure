using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MothlyBudgetManagement.Operations
{
    internal class ExpenseManager
    {
        public static void expense(int month, double ammount)
        {
            if (month < 1 || month > 12)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(month),
                    "Month must be between 1 and 12."
                    );

            }

            if (ammount <= 0)
            {
                throw new ArgumentException(
                    "Expense amount must be positive."
                    );
            }


            int index = month - 1;

            BudgetData.expenses[index] += (decimal)ammount;
        }
    }
}


    

