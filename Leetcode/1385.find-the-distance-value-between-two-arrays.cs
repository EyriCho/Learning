/*
 * @lc app=leetcode id=1385 lang=csharp
 *
 * [1385] Find the Distance Value Between Two Arrays
 */

// @lc code=start
public class Solution {
    public int FindTheDistanceValue(int[] arr1, int[] arr2, int d) {
        int result = 0;
        bool valid = false;

        foreach (int num1 in arr1)
        {
            valid = true;
            foreach (int num2 in arr2)
            {
                if (Math.Abs(num1 - num2) <= d)
                {
                    valid = false;
                    break;
                }
            }

            if (valid)
            {
                result++;
            }
        }

        return result;
    }
}
// @lc code=end

