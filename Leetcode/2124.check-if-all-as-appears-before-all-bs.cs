/*
 * @lc app=leetcode id=2124 lang=csharp
 *
 * [2124] Check if All A's Appears Before All B's
 */

// @lc code=start
public class Solution {
    public bool CheckString(string s) {
        int lastA = -1,
            firstB = s.Length;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == 'a')
            {
                lastA = i;
            }
            else
            {
                firstB = Math.Min(firstB, i);
            }
        }

        return lastA < firstB;
    }
}
// @lc code=end

