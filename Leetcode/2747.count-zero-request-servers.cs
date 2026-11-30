/*
 * @lc app=leetcode id=2747 lang=csharp
 *
 * [2747] Count Zero Request Servers
 */

// @lc code=start
public class Solution {
    public int[] CountServers(int n, int[][] logs, int x, int[] queries) {
        Array.Sort(logs, (a, b) => a[1].CompareTo(b[1]));
        int[] queryIndexes = Enumerable.Range(0, queries.Length).ToArray();
        Array.Sort(queryIndexes, (a, b) => queries[a].CompareTo(queries[b]));
        int[] result = new int[queries.Length];
        int[] counts = new int[n + 1];
        int serverCount = 0,
            l = 0,
            r = 0;
        foreach (int idx in queryIndexes)
        {
            while (r < logs.Length && logs[r][1] <= queries[idx])
            {
                if (counts[logs[r][0]]++ == 0)
                {
                    serverCount++;
                }
                r++;
            }

            queries[idx] -= x;
            while (l < logs.Length && logs[l][1] < queries[idx])
            {
                if (--counts[logs[l][0]] == 0)
                {
                    serverCount--;
                }
                l++;
            }

            result[idx] = n - serverCount;
        }

        return result;
    }
}
// @lc code=end

