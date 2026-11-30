/*
 * @lc app=leetcode id=3551 lang=csharp
 *
 * [3551] Minimum Swaps to Sort by Digit Sum
 */

// @lc code=start
public class Solution {
    public int MinSwaps(int[] nums) {
        long[] keys = new long[nums.Length];
        long sum = 0L;
        int num = 0;
        for (int i = 0; i < nums.Length; i++)
        {
            num = nums[i];
            sum = 0L;
            while (num > 0)
            {
                sum += num % 10;
                num /= 10;
            }
            keys[i] = sum << 32 | nums[i];
        }
        Array.Sort(keys);
        Dictionary<int, int> dict = new ();
        for (int i = 0; i < nums.Length; i++)
        {
            dict[(int)keys[i]] = i;
        }
        int[] homes = new int[nums.Length];
        for (int i = 0; i < nums.Length; i++)
        {
            homes[i] = dict[nums[i]];
        }

        int result = 0,
            j = 0;
        for (int i = 0; i < nums.Length; i++)
        {
            while (homes[i] != i)
            {
                j = homes[i];
                homes[i] = homes[j];
                homes[j] = j;
                result++;
            }
        }

        return result;
    }
}
// @lc code=end

