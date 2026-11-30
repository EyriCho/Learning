/*
 * @lc app=leetcode id=2913 lang=csharp
 *
 * [2913] Subarrays Distinct Element Sum of Squares I
 */

// @lc code=start
public class Solution {
    public int SumCounts(IList<int> nums) {
        HashSet<int> set = new ();
        int result = 0;
        
        for (int r = 0; r < nums.Count; r++)
        {
            set.Clear();
            for (int l = r; l >= 0; l--)
            {
                set.Add(nums[l]);

                result += set.Count * set.Count;
            }
        }

        return result;
    }
}
// @lc code=end

