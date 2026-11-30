namespace DotNet11.Core.Platform;

public static class WarehouseSearch
{
    /// <summary>
    /// C# 15 labeled <c>break</c> and <c>continue</c>.
    /// <c>#</c> skips the rest of that aisle. <c>G</c> stops the whole search.
    /// The label names the outer loop, so the inner loop does not need a flag.
    /// </summary>
    public static (int Row, int Column)? FindFirstGoal(char[,] grid)
    {
        (int Row, int Column)? found = null;

        aisles: for (int row = 0; row < grid.GetLength(0); row++)
        {
            for (int column = 0; column < grid.GetLength(1); column++)
            {
                char cell = grid[row, column];
                if (cell == '#')
                {
                    continue aisles;
                }

                if (cell == 'G')
                {
                    found = (row, column);
                    break aisles;
                }
            }
        }

        return found;
    }
}
