/*
 * @lc app=leetcode id=3619 lang=csharp
 *
 * [3619] Count Islands With Total Value Divisible by K
 */

// @lc code=start
public class Solution {
    public int CountIslands(int[][] grid, int k) {
        int[,] ds = new int[,] {
            { 0, 1 },
            { 1, 0 },
            { 0, -1 },
            { -1, 0 },
        };

        int result = 0;

        long Dfs(int x, int y)
        {
            long s = grid[x][y];
            int i = 0,
                j = 0;
            
            grid[x][y] = 0;
            for (int d = 0; d < 4; d++)
            {
                i = x + ds[d, 0];
                j = y + ds[d, 1];

                if (i >= 0 && i < grid.Length &&
                    j >= 0 && j < grid[0].Length &&
                    grid[i][j] > 0)
                {
                    s += Dfs(i, j);
                }
            }

            return s;
        }

        long sum = 0L;
        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[0].Length; j++)
            {
                if (grid[i][j] == 0)
                {
                    continue;
                }

                sum = Dfs(i, j);
                if (sum % k == 0)
                {
                    result++;
                }
            }
        }

        return result;
    }
}
// @lc code=end

