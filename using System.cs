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

            int rowCount = sales.GetLength(0);
            int columnCount = sales.GetLength(1);
            int highestTotal = int.MinValue;
            int grandTotal = 0;
            int[] winningBranches = new int[rowCount];
            int winningBranchCount = 0;

            for (int row = 0; row < rowCount; row++)
            {
                int sum = 0;

                for (int col = 0; col < columnCount; col++)
                {
                    sum += sales[row, col];
                }

                grandTotal += sum;

                if (sum > highestTotal)
                {
                    highestTotal = sum;
                    winningBranchCount = 1;
                    winningBranches[0] = row + 1;
                }
                else if (sum == highestTotal)
                {
                    winningBranches[winningBranchCount] = row + 1;
                    winningBranchCount++;
                }
            }

            Console.WriteLine($"Highest total sales: {highestTotal}");
            Console.Write("Winning Branch(es):");
            for (int i = 0; i < winningBranchCount; i++)
            {
                Console.Write($" {winningBranches[i]}");
            }
            Console.WriteLine();
            Console.WriteLine($"Grand total sales: {grandTotal}");
        }
    }
}