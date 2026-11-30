/*
 * @lc app=leetcode id=2567 lang=csharp
 *
 * [2567] Minimum Score by Changing Two Elements
 */

// @lc code=start
public class Solution {
    public int MinimizeSum(int[] nums) {
        if (nums.Length == 3)
        {
            return 0;
        }
        int min1 = int.MaxValue, min2 = int.MaxValue, min3 = int.MaxValue,
            max1 = 0, max2 = 0, max3 = 0;
        
        foreach (int num in nums)
        {
            if (num > max1)
            {
                max3 = max2;
                max2 = max1;
                max1 = num;
            }
            else if (num > max2)
            {
                max3 = max2;
                max2 = num;
            }
            else if (num > max3)
            {
                max3 = num;
            }

            if (num < min1)
            {
                min3 = min2;
                min2 = min1;
                min1 = num;
            }
            else if (num < min2)
            {
                min3 = min2;
                min2 = num;
            }
            else if (num < min3)
            {
                min3 = num;
            }
        }
        int result = Math.Min(max1 - min3, max2 - min2);
        result = Math.Min(result, max3 - min1);
        return result;
    }
}
// @lc code=end

