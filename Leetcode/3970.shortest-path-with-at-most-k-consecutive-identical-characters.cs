/*
 * @lc app=leetcode id=3970 lang=csharp
 *
 * [3970] Shortest Path With At Most K Consecutive Identical Characters 
 */

// @lc code=start
public class Solution {
    public int ShortestPath(int n, int[][] edges, string labels, int k) {
        if (n == 1)
        {
            return 0;
        }

        List<int[]>[] maps = new List<int[]>[n];
        for (int i = 0; i < n; i++)
        {
            maps[i] = new ();
        }
        foreach (int[] edge in edges)
        {
            maps[edge[0]].Add(edge);
        }

        long[,] dp = new long[n,k + 1];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j <= k; j++)
            {
                dp[i, j] = int.MaxValue;
            }
        }
        PriorityQueue<(int, int, long), long> queue = new ();
        dp[0, 1] = 0;
        queue.Enqueue((0, 1, 0L), 0L);
        int idx = 0,
            pathCount = 0,
            nextCount = 0;
        long pathWeight = 0,
            nextWeight = 0;
        while (queue.Count > 0)
        {
            (idx, pathCount, pathWeight) = queue.Dequeue();

            if (pathWeight > dp[idx, pathCount])
            {
                continue;
            }
            if (idx == n - 1)
            {
                return (int)pathWeight;
            }
            
            foreach (int[] next in maps[idx])
            {
                nextCount = labels[idx] == labels[next[1]] ?
                    pathCount + 1 : 1;
                if (nextCount > k)
                {
                    continue;
                }

                nextWeight = pathWeight + next[2];
                if (nextWeight < dp[next[1], nextCount])
                {
                    dp[next[1], nextCount] = nextWeight;
                    queue.Enqueue((next[1], nextCount, nextWeight), nextWeight);
                }
            }
        }

        return -1;
    }
}
// @lc code=end

