/*
 * @lc app=leetcode id=3863 lang=csharp
 *
 * [3863] Minimum Operations to Sort a String
 */

// @lc code=start
public class Solution {
    public int MinOperations(string s) {
        int i = 1;
        while (i < s.Length && s[i] >= s[i - 1])
        {
            i++;
        }

        if (i == s.Length)
        {
            return 0;
        }
        else if (s.Length == 2)
        {
            return -1;
        }

        char min = 'z', max = 'a';
        int minCount = 0, maxCount = 0;
        foreach (char c in s)
        {
            if (c < min)
            {
                min = c;
                minCount = 1;
            }
            else if (c == min)
            {
                minCount++;
            }

            if (c > max)
            {
                max = c;
                maxCount = 1;
            }
            else if (c == max)
            {
                maxCount++;
            }
        }
        
        if (s[0] == min || s[^1] == max)
        {
            return 1;
        }
        else if (s[0] == max && s[^1] == min &&
            maxCount == 1 && minCount == 1)
        {
            return 3;
        }
        else
        {
            return 2;
        }
    }
}
// @lc code=end

