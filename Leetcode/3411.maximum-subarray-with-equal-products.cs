/*
 * @lc app=leetcode id=3411 lang=csharp
 *
 * [3411] Maximum Subarray With Equal Products
 */

// @lc code=start
public class Solution {
    public int MaxLength(int[] nums) {
        long Gcd(long a, long b)
        {
            if (b > a)
            {
                (a, b) = (b, a);
            }
            long temp = 0;

            while (b > 0)
            {
                temp = a % b;
                a = b;
                b = temp;
            }

            return a;
        }

        int result = 0;
        long product = 0L,
            gcd = 0L,
            lcm = 0L;
        for (int i = 0; i < nums.Length; i++)
        {
            product = nums[i];
            gcd = nums[i];
            lcm = nums[i];
            for (int j = i + 1; j < nums.Length; j++)
            {
                product *= nums[j];
                gcd = Gcd(gcd, nums[j]);
                lcm = lcm * nums[j] / Gcd(lcm, nums[j]);
                if (product > gcd * lcm)
                {
                    break;
                }
                if (product == gcd * lcm)
                {
                    result = Math.Max(result, j - i + 1);
                }
            }
        }

        return result;
    }
}
// @lc code=end

