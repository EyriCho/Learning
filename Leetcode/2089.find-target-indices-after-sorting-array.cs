/*
 * @lc app=leetcode id=2089 lang=csharp
 *
 * [2089] Find Target Indices After Sorting Array
 */

// @lc code=start
public class Solution {
    public IList<int> TargetIndices(int[] nums, int target) {
        int smaller = 0,
            count = 0;
        
        foreach (int num in nums)
        {
            if (num < target)
            {
                smaller++;
            }
            else if (num == target)
            {
                count++;
            }
        }

        List<int> result = new ();
        for (int i = 0; i < count; i++)
        {
            result.Add(smaller + i);
        }

        return result;
    }
}
// @lc code=end

