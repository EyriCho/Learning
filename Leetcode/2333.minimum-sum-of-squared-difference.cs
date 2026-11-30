/*
 * @lc app=leetcode id=2333 lang=csharp
 *
 * [2333] Minimum Sum of Squared Difference
 */

// @lc code=start
public class Solution {
    public long MinSumSquareDiff(int[] nums1, int[] nums2, int k1, int k2) {
        int[] buckets = new int[100_001];
        int max = 0,
            diff = 0,
            k = k1 + k2,
            move = 0;
        long sum = 0L,
            result = 0L;
        for (int i = 0; i < nums1.Length; i++)
        {
            diff = Math.Abs(nums1[i] - nums2[i]);
            buckets[diff]++;
            sum += diff;
            max = Math.Max(max, diff);
        }

        if (sum <= k)
        {
            return 0L;
        }

        for (int i = max; i > 0; i--)
        {
            move = Math.Min(k, buckets[i]);
            buckets[i] -= move;
            buckets[i - 1] += move;
            k -= move;
            if (k <= 0)
            {
                break;
            }
        }

        for (int i = 1; i <= max; i++)
        {
            result += (long)i * i * buckets[i];
        }
        return result;
    }
}
// @lc code=end

