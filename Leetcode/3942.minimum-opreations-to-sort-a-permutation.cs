/*
 * @lc app=leetcode id=3942 lang=csharp
 *
 * [3942] Minmum Operations to Sort a Permutation
 */

// @lc code=start
public class Solution {
    public int MinOperations(int[] nums) {
        if (nums.Length == 1)
        {
            return 0;
        }

        int start = Array.IndexOf(nums, 0);
        bool asc = true;
        bool desc = true;
        int val = 0;

        for (int i = 1; i < nums.Length; i++)
        {
            val = nums[(start + i) % nums.Length];

            if (val != i)
            {
                asc = false;
            }

            if (val != nums.Length - i)
            {
                desc = false;
            }

            if (!asc && !desc)
            {
                return -1;
            }
        }

        if (asc)
        {
            return Math.Min(start, nums.Length - start + 2);
        }

        return Math.Min(nums.Length - start, start + 2);
    }
}
// @lc code=end

