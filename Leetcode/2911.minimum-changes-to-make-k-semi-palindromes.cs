/*
 * @lc app=leetcode id=2911 lang=csharp
 *
 * [2911] Minimum Changes to Make K Semi-palindromes
 */

// @lc code=start
public class Solution {
    public int MinimumChanges(string s, int k) {
        int[,] costs = new int[s.Length, s.Length];
        for (int i = 0; i < s.Length; i++)
        {
            for (int j = i; j < s.Length; j++)
            {
                costs[i, j] = int.MaxValue;
            }
        }

        int len = 0,
            best = 0,
            cost = 0,
            subLen = 0;
        for (int l = 0; l < s.Length; l++)
        {
            for (int r = l + 1; r < s.Length; r++)
            {
                len = r - l + 1;
                best = int.MaxValue;
                for (int d = 1; d < len; d++)
                {
                    if (len % d != 0)
                    {
                        continue;
                    }

                    cost = 0;
                    subLen = len / d;
                    for (int g = 0; g < d; g++)
                    {
                        for (int idx = 0; idx < subLen / 2; idx++)
                        {
                            if (s[l + g + d * idx] != s[l + g + d * (subLen - 1 - idx)])
                            {
                                cost++;
                            }
                        }
                    }
                    best = Math.Min(best, cost);
                }

                costs[l, r] = best;
            }
        }

        int[,] dp = new int[s.Length + 1, k + 1];
        for (int i = 0; i <= s.Length; i++)
        {
            for (int j = 0; j <= k; j++)
            {
                dp[i, j] = int.MaxValue;
            }
        }
        dp[0, 0] = 0;

        for (int i = 1; i <= s.Length; i++)
        {
            for (int g = 1; g <= k; g++)
            {
                for (int prev = 0; prev <= i - 2; prev++)
                {
                    if (dp[prev, g - 1] != int.MaxValue &&
                        costs[prev, i - 1] != int.MaxValue)
                    {
                        dp[i, g] = Math.Min(dp[i, g], dp[prev, g - 1] + costs[prev, i - 1]);
                    }
                }
            }
        }

        return dp[s.Length, k];
    }
}
// @lc code=end

