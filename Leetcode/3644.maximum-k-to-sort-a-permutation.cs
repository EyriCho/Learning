/*
 * @lc app=leetcode id=3644 lang=csharp
 *
 * [3644] Maximum K to Sort a Permutation
 */

// @lc code=start
public class Solution {
    public int SortPermutation(int[] nums) {
        int result = int.MaxValue;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] != i)
            {
                result &= i;
            }
        }

        return result == int.MaxValue ? 0 : result;
    }
}
// @lc code=end

