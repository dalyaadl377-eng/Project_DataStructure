
using System;

namespace MothlyBudgetManagement
{
    public static class BudgetData
    {
        public static readonly string[] months = new string[12];

        public static readonly decimal[] limits = new decimal[12];

        public static readonly decimal[] expenses = new decimal[12];

        public static void InitializeData()
        {
            string[] monthNames =
            {
                "January", "February", "March",
                "April", "May", "June",
                "July", "August", "September",
                "October", "November", "December"
            };

            decimal[] budgetLimits =
            {
                3000, 3500, 4000, 3200,
                4500, 5000, 3800, 4200,
                3500, 4000, 4800, 5500
            };

            for (int i = 0; i < 12; i++)
            {
                months[i] = monthNames[i];
                limits[i] = budgetLimits[i];
                expenses[i] = 0;
            }
        }

        public static decimal CalculateBalance(int month)
        {
            if (month < 1 || month > 12)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(month),
                    "Month must be between 1 and 12."
                );
            }

            int index = month - 1;

            return limits[index] - expenses[index];
        }
    }
}
