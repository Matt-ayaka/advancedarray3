using System;

namespace advancedarray3
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] sales =
            {
                { 12, 15, 8, 10},
                {9, 7, 14, 11},
                {20,18, 16, 22}
            };

            int [] rowTotals = new int[sales.GetLength(0)];

            for (int row = 0; row < sales.GetLenght(0); row++)
            {
                int sum = 0;

                for (int col = 0; col < sales.GetLength(1); col++)
                {
                    sum += sales[row, col];
                }

                rowTotals[row] = sum;
            }

            int highestTotal = rowTotals[0];
            int grandTotal = 0;

            for (int i = 0; i < rowTotals.Length; i++)
            {
                grandTotal += rowTotals[i];

                if  (rowTotals[i] > highestTotal)
                {
                    highestTotal = rowTotals[i];
                }
            }

            Console.WriteLine($"Highest total sales: {highestTotal}");
            Console.Write($"Winning Branch(es): {grandTotal}");

            for (int i = 0; i < rowTotals.Length; i++)
            {
                if (rowTotals[i] == highestTotal)
                {
                    Console.Write($" {i + 1}");
                }
            }
        }
    }
}