/*
 * @lc app=leetcode id=3789 lang=csharp
 *
 * [3789] Minimum Cost to Acquire Required Items
 */

// @lc code=start
public class Solution {
    public long MinimumCost(int cost1, int cost2, int costBoth, int need1, int need2) {
        long result = 0L;
        int minNeed = Math.Min(need1, need2);
        result += 1L * Math.Min(cost1 + cost2, costBoth) * minNeed;
        if (minNeed < need1)
        {
            result += 1L * Math.Min(cost1, costBoth) * (need1 - minNeed);
        }
        if (minNeed < need2)
        {
            result += 1L * Math.Min(cost2, costBoth) * (need2 - minNeed);
        }
        return result;
    }
}
// @lc code=end

