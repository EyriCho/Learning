/*
 * @lc app=leetcode id=2243 lang=csharp
 *
 * [2243] Calculate Digit Sum of a String
 */

// @lc code=start
public class Solution {
    public string DigitSum(string s, int k) {
        int[] digits = new int[s.Length];
        for (int i = 0; i < s.Length; i++)
        {
            digits[i] = s[i] - '0';
        }

        int length = s.Length,
            l = 0,
            sum = 0,
            newLength = 0;
        while (length > k)
        {
            newLength = 0;
            sum = 0;
            for (int i = 0; i < length; i++)
            {
                sum += digits[i];
                if ((i + 1) % k == 0)
                {
                    if (sum == 0)
                    {
                        digits[newLength++] = 0;
                        continue;
                    }

                    l = newLength;
                    while (sum > 0)
                    {
                        digits[newLength++] = sum % 10;
                        sum /= 10;
                    }
                    Array.Reverse(digits, l, newLength - l);
                }
            }

            if (length % k != 0)
            {
                if (sum == 0)
                {
                    digits[newLength++] = 0;
                }
                else
                {
                    l = newLength;
                    while (sum > 0)
                    {
                        digits[newLength++] = sum % 10;
                        sum /= 10;
                    }
                    Array.Reverse(digits, l, newLength - l);
                }
           }
           length = newLength;
        }

        char[] array = new char[length];
        for (int i = 0; i < length; i++)
        {
            array[i] = (char)(digits[i] + '0');
        }
        
        return new string(array);
    }
}
// @lc code=end

