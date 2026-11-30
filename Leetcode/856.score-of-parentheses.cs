/*
 * @lc app=leetcode id=856 lang=csharp
 *
 * [856] Score of Parentheses
 */

// @lc code=start
public class Solution {
    public int ScoreOfParentheses(string s) {
        int result = 0,
            depth = 0;

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '(')
            {
                depth++;
            }
            else
            {
                depth--;
                if (s[i - 1] == '(')
                {
                    result += 1 << depth;
                }
            }
        }

        return result;
    }
}
// @lc code=end

