/*
 * @lc app=leetcode id=1254 lang=csharp
 *
 * [1254] Number of Closed Islands
 */

// @lc code=start
public class Solution {
        int lastColumn = grid[0].Length - 1,
            lastRow = grid.Length - 1;
        int[,] ds = new int[,]
        {
            { 0, 1 },
            { 1, 0 },
            { 0, -1 },
            { -1, 0 },
        };

        void Dfs (int x, int y, int color)
        {
            int i = 0, j = 0;
            grid[x][y] = color;
            for (int d = 0; d < 4; d++)
            {
                i = x + ds[d, 0];
                j = y + ds[d, 1];

                if (i >= 0 && i < grid.Length &&
                    j >= 0 && j < grid[0].Length &&
                    grid[i][j] == 0)
                {
                    Dfs(i, j, color);
                }
            }
        }

        for (int i = 0; i < lastRow; i++)
        {
            if (grid[i][0] == 0)
            {
                Dfs(i, 0, 1);
            }
            if (grid[grid.Length - 1 - i][lastColumn] == 0)
            {
                Dfs(grid.Length - 1 - i, lastColumn, 1);
            }
        }

        for (int j = 1; j < grid[0].Length; j++)
        {
            if (grid[0][j] == 0)
            {
                Dfs(0, j, 1);
            }
            if (grid[lastRow][grid[0].Length - 1 - j] == 0)
            {
                Dfs(lastRow, grid[0].Length - 1 - j, 1);
            }
        }

        int result = 0;

        for (int i = 1; i < lastRow; i++)
        {
            for (int j = 1; j < lastColumn; j++)
            {
                if (grid[i][j] == 0)
                {
                    Dfs(i, j, ++result);
                }
            }
        }

        return result;
    }
}
// @lc code=end

