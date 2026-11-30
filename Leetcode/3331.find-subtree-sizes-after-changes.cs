/*
 * @lc app=leetcode id=3331 lang=csharp
 *
 * [3331] Find Subtree Sizes After Changes
 */

// @lc code=start
public class Solution {
    public int[] FindSubtreeSizes(int[] parent, string s) {
        HashSet<int>[] childs = new HashSet<int>[s.Length];
        for (int i = 0; i < s.Length; i++)
        {
            childs[i] = new ();
        }
        for (int i = 1; i < s.Length; i++)
        {
            childs[parent[i]].Add(i);
        }

        int[] lastSeen = new int[26];
        Array.Fill(lastSeen, -1);

        void Dfs(int idx)
        {
            int c = s[idx] - 'a',
                last = lastSeen[c];

            if (last != -1)
            {
                parent[idx] = last;
            }
            lastSeen[c] = idx;

            foreach (int child in childs[idx])
            {
                Dfs(child);
            }

            lastSeen[c] = last;
        }

        Dfs(0);
        for (int i = 0; i < s.Length; i++)
        {
            childs[i].Clear();
        }
        for (int i = 1; i < s.Length; i++)
        {
            childs[parent[i]].Add(i);
        }

        int[] result = new int[s.Length];
        int Count(int idx)
        {
            result[idx] = 1;
            foreach (int child in childs[idx])
            {
                result[idx] += Count(child);
            }
            return result[idx];
        }

        Count(0);
        return result;
    }
}
// @lc code=end

