/*
 * @lc app=leetcode id=3946 lang=csharp
 *
 * [3946] Maximum Number of Items From Sale I
 */

// @lc code=start
public class Solution {
    public int MaximumSaleItems(int[][] items, int budget) {
        int[] dp = new int[budget + 1];
        int min = 1500,
            count = 0,
            result = 0;
        for (int i = 0; i < items.Length; i++)
        {
            min = Math.Min(min, items[i][1]);
            count = 0;
            for (int j = 0; j < items.Length; j++)
            {
                if (items[j][0] % items[i][0] == 0)
                {
                    count++;
                }
            }

            for (int b = budget; b >= items[i][1]; b--)
            {
                dp[b] = Math.Max(dp[b], dp[b - items[i][1]] + count);
            }
        }

        for (int b = 1; b <= budget; b++)
        {
            result = Math.Max(result, dp[b] + (budget - b) / min);
        }

        return result;
    }
}
// @lc code=end

