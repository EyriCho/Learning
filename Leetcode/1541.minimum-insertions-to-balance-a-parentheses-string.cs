/*
 * @lc app=leetcode id=1541 lang=csharp
 *
 * [1541] Minimum Insertions to Balance a Parentheses String
 */

// @lc code=start
public class Solution {
    public int MinInsertions(string s) {
        int result = 0,
            idx = 0,
            last = s.Length - 1,
            left = 0;

        while (idx < s.Length)
        {
            if (s[idx] == '(')
            {
                left++;
                idx++;
            }
            else
            {
                if (left > 0)
                {
                    left--;
                }
                else
                {
                    result++;
                }

                if (idx < last && s[idx + 1] == ')')
                {
                    idx += 2;
                }
                else
                {
                    result++;
                    idx++;
                }
            }
        }
        
        result += left << 1;
        return result;
    }
}
// @lc code=end

