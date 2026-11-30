/*
 * @lc app=leetcode id=3041 lang=csharp
 *
 * [3041] Maximize Consecutive Elements in an Array After Modification
 */

// @lc code=start
public class Solution {
    public int MaxSelectedElements(int[] nums) {
        Array.Sort(nums);
        Dictionary<int, int> dict = new ();
        int result = 1,
            prevCount = 0,
            currentCount = 0,
            nextCount = 0;
        foreach (int num in nums)
        {
            dict.TryGetValue(num - 1, out prevCount);
            dict.TryGetValue(num, out currentCount);
            dict.TryGetValue(num + 1, out nextCount);
            dict[num] = Math.Max(currentCount, prevCount + 1);
            dict[num + 1] = Math.Max(nextCount, currentCount + 1);
            result = Math.Max(result, Math.Max(dict[num], dict[num + 1]));
        }

        return result;
    }
}
// @lc code=end

