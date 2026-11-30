/*
 * @lc app=leetcode id=3723 lang=csharp
 *
 * [3723] Maximize Sum of Squares of Digits
 */

// @lc code=start
public class Solution {
    public string MaxSumOfSquares(int num, int sum) {
        if (sum > num * 9)
        {
            return string.Empty;
        }

        char[] array = new char[num];
        int digit = 0;
        for (int i = 0; i < num; i++)
        {
            digit = Math.Min(9, sum);
            array[i] = (char)('0' + digit);
            sum -= digit;
        }

        return new string(array);
    }
}
// @lc code=end

