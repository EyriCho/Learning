/*
 * @lc app=leetcode id=22 lang=csharp
 *
 * [22] Generate Parentheses
 */

// @lc code=start
public class Solution {
    public IList<string> GenerateParenthesis(int n) {
        List<string> result = new ();
        char[] array = new char[n << 1];

        void Helper(int idx, int l, int r)
        {
            if (l == 0 && r == 0)
            {
                result.Add(new string(array));
                return ;
            }

            if (l == 0)
            {
                while (r-- > 0)
                {
                    array[idx++] = ')';
                }
                result.Add(new string(array));
                return;
            }

            array[idx] = '(';
            Helper(idx + 1, l - 1, r);

            if (l < r)
            {
                array[idx] = ')';
                Helper(idx + 1, l, r - 1);
            }
        }

        Helper(0, n, n);

        return result;
    }
}
// @lc code=end

