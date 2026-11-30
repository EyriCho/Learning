/*
 * @lc app=leetcode id=1524 lang=csharp
 *
 * [1524] Number of Sub-arrays With Odd Sum
 */

// @lc code=start
public class Solution {
    public int NumOfSubarrays(int[] arr) {
        long result = 0L,
            sum = 0L,
            odd = 0L,
            even = 1L;
            
        foreach (int num in arr)
        {
            sum += num;
            if ((sum & 1) == 0)
            {
                result += odd;
                even++;
            }
            else
            {
                result += even;
                odd++;
            }
        }
        return (int)(result % 1_000_000_007L);
    }
}
// @lc code=end

