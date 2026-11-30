/*
 * @lc app=leetcode id=3693 lang=csharp
 *
 * [3693] Climbing Stairs II
 */

// @lc code=start
public class Solution {
    public int ClimbStairs(int n, int[] costs) {
        int prev3 = 0, prev2 = 0,
            prev1 = 0, result = 0;
        
        for (int i = 0; i < n; i++)
        {
            result = Math.Min(Math.Min(prev3 + 9, prev2 + 4), prev1 + 1) +
                costs[i];

            prev3 = prev2;
            prev2 = prev1;
            prev1 = result;
        }
        
        return result;
    }
}
// @lc code=end

