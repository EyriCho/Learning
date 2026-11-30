/*
 * @lc app=leetcode id=1021 lang=csharp
 *
 * [1021] Remove Outermost Parentheses
 */

// @lc code=start
public class Solution {
    public string RemoveOuterParentheses(string s) {
        char[] array = new char[s.Length];
        int idx = 0,
            level = 0;

        foreach (char c in s)
        {
            if (c == '(')
            {
                level++;
            }

            if (level > 1)
            {
                array[idx++] = c;
            }

            if (c == ')')
            {
                level--;
            }
        }

        return new string(array, 0, idx);
    }
}
// @lc code=end

