/*
 * @lc app=leetcode id=2778 lang=csharp
 *
 * [2778] Sum of Squares of Special Elements 
 */

// @lc code=start
public class Solution {
    public int SumOfSquares(int[] nums) {
        int result = 0;
        for (int i = 0; i < nums.Length; i++)
        {
            if (nums.Length % (i + 1) != 0)
            {
                continue;
            }

            result += nums[i] * nums[i];
        }

        return result;
    }
}
// @lc code=end

