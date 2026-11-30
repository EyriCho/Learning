/*
 * @lc app=leetcode id=1569 lang=csharp
 *
 * [1569] Number of Ways to Reorder Array to Get Same BST
 */

// @lc code=start
public class Solution {
    public int NumOfWays(int[] nums) {
        long mod = 1_000_000_007L;
        long[,] pascalTable = new long[nums.Length, nums.Length];
        for (int i = 0; i < nums.Length; i++)
        {
            pascalTable[i, 0] = pascalTable[i, i] = 1L;
        }
        for (int len = 2; len < nums.Length; len++)
        {
            for (int select = 1; select < len; select++)
            {
                pascalTable[len, select] = (pascalTable[len - 1, select - 1] +
                    pascalTable[len - 1, select]) % mod;
            }
        }

        long Dfs(IList<int> list)
        {
            if (list.Count < 3)
            {
                return 1L;
            }

            List<int> left = new (),
                right = new ();

            for (int i = 1; i < list.Count; i++)
            {
                if (list[i] < list[0])
                {
                    left.Add(list[i]);
                }
                else
                {
                    right.Add(list[i]);
                }
            }

            long leftWays = Dfs(left) % mod,
                rightWays = Dfs(right) % mod;

            return (leftWays * rightWays % mod) * pascalTable[list.Count - 1, left.Count] % mod;
        }

        return (int)((Dfs(nums.ToList()) - 1) % mod);
    }
}
// @lc code=end

