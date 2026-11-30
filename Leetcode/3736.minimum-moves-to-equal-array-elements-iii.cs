/*
 * @lc app=leetcode id=3736 lang=csharp
 *
 * [3736] Minimum Moves to Equal Array Elements III
 */

// @lc code=start
public class Solution {
    public int MinMoves(int[] nums) {
        int result = 0,
            max = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] > max)
            {
                result += (nums[i] - max) * i;
                max = nums[i];
            }
            else
            {
                result += max - nums[i];
            }
        }
        
        return result;
    }
}
// @lc code=end

