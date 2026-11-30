/*
 * @lc app=leetcode id=3364 lang=csharp
 *
 * [3364] Minimum Positive Sum Subarray 
 */

// @lc code=start
public class Solution {
    public int MinimumSumSubarray(IList<int> nums, int l, int r) {
        Span<int> prefixSum = stackalloc int[nums.Count + 1];
        for (int i = 0; i < nums.Count; i++)
        {
            prefixSum[i + 1] = prefixSum[i] + nums[i];
        }

        int result = int.MaxValue,
            sum = 0;
        for (int size = l; size <= r; size++)
        {
            for (int right = size; right <= nums.Count; right++)
            {
                sum = prefixSum[right] - prefixSum[right - size];
                if (sum > 0)
                {
                    result = Math.Min(result, sum);
                }
            }
        }

        return result == int.MaxValue ? -1 : result;
    }
}
// @lc code=end

