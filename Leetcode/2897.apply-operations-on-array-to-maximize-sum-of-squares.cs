/*
 * @lc app=leetcode id=2897 lang=csharp
 *
 * [2897] Apply Operations on Array to Maximize Sum of Squares
 */

// @lc code=start
public class Solution {
    public int MaxSum(IList<int> nums, int k) {
        const int mod = 1_000_000_007;
        int[] bitCounts = new int[30];

        int mask = 1;
        foreach (int num in nums)
        {
            mask = 1;
            for (int i = 0; i < 30; i++)
            {
                if ((num & mask) > 0)
                {
                    bitCounts[i]++;
                }
                mask <<= 1;
            }
        }

        long result = 0L,
            current = 0;
        for (int i = 0; i < k; i++)
        {
            current = 0L;
            mask = 1;

            for (int j = 0; j < 30; j++)
            {
                if (bitCounts[j] > 0)
                {
                    current |= mask;
                    bitCounts[j]--;
                }
                mask <<= 1;
            }

            result = (result + current * current) % mod;
        }

        return (int)result;
    }
}
// @lc code=end

