/*
 * @lc app=leetcode id=3963 lang=csharp
 *
 * [3963] Create Grid With Exactly One Path
 */

// @lc code=start
public class Solution {
    public string[] CreateGrid(int m, int n) {
        string[] result = new string[m];
        char[] array = new char[n];
        Array.Fill(array, '.');
        result[0] = new string(array);
        for (int j = n - 2; j >= 0; j--)
        {
            array[j] = '#';
        }
        for (int i = 1; i < m; i++)
        {
            result[i] = new string(array);
        }
        return result;
    }
}
// @lc code=end

