/*
 * @lc app=leetcode id=2914 lang=csharp
 *
 * [2914] Minimum Number of Changes to Make Binary String Beautiful
 */

// @lc code=start
public class Solution {
    public int MinChanges(string s) {
        int result = 0;
        for (int i = 0; i < s.Length; i += 2)
        {
            if (s[i] != s[i + 1])
            {
                result++;
            }
        }
    }
}
// @lc code=end

