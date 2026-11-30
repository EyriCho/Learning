/*
 * @lc app=leetcode id=3882 lang=csharp
 *
 * [3882] Minimum XOR Path in a Grid
 */

// @lc code=start
public class Solution {
    public int MinCost(int[][] grid) {
        bool[][] dp = new bool[grid[0].Length][];
        bool[] next = new bool[1024];
        for (int j = 0; j < grid[0].Length; j++)
        {
            dp[j] = new bool[1024];
        }
        dp[0][grid[0][0]] = true;

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j <  grid[0].Length; j++)
            {
                if (i == 0 && j == 0)
                {
                    continue;
                }

                Array.Fill(next, false);

                for (int xor = 0; xor < 1024; xor++)
                {
                    if (dp[j][xor] || (j > 0 && dp[j - 1][xor]))
                    {
                        next[xor ^ grid[i][j]] = true;
                    }
                }

                Array.Copy(next, dp[j], 1024);
            }
        }

        return Array.IndexOf(dp[^1], true);
    }
}
// @lc code=end

