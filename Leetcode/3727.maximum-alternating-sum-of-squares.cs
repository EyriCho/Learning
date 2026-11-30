/*
 * @lc app=leetcode id=3727 lang=csharp
 *
 * [3727] Maximum Alternating Sum of Squares
 */

// @lc code=start
public class Solution {
    public long MaxAlternatingSum(int[] nums) {
        int[] counts = new int[40_001];
        int need = nums.Length >> 1,
            c = 0;
        long total = 0L,
            small = 0L;
        foreach (int num in nums)
        {
            if (num < 0)
            {
                counts[-num]++;
            }
            else
            {
                counts[num]++;
            }
            total += num * num;
        }

        for (int i = 0; need > 0; i++)
        {
            if (counts[i] == 0)
            {
                continue;
            }
            c = Math.Min(need, counts[i]);
            small += (long)c * i * i;
            need -= c;
        }

        return total - (small << 1);
    }
}
// @lc code=end

