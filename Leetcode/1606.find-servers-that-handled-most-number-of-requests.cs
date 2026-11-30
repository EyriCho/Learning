/*
 * @lc app=leetcode id=1606 lang=csharp
 *
 * [1606] Find Servers That Handled Most Number of Requests
 */

// @lc code=start
public class Solution {
    public IList<int> BusiestServers(int k, int[] arrival, int[] load) {
        int[] counts = new int[k];
        PriorityQueue<int, int> freeServers = new ();
        PriorityQueue<(int until, int server), int> workingServers = new ();
        for (int i = 0; i < k; i++)
        {
            freeServers.Enqueue(i, i);
        }

        int s = 0,
            serverToFree = 0,
            max = 0;
        for (int i = 0; i < arrival.Length; i++)
        {
            while (workingServers.Count > 0 &&
                workingServers.Peek().until <= arrival[i])
            {
                (_, s) = workingServers.Dequeue();
                serverToFree = ((s - i) % k + k) % k + i;
                freeServers.Enqueue(serverToFree, serverToFree);
            }

            if (freeServers.Count > 0)
            {
                s = freeServers.Dequeue() % k;
                counts[s]++;
                workingServers.Enqueue((arrival[i] + load[i], s), arrival[i] + load[i]);
                max = Math.Max(max, counts[s]);
            }
        }

        List<int> result = new ();
        for (int i = 0; i < k; i++)
        {
            if (counts[i] == max)
            {
                result.Add(i);
            }
        }

        return result;
    }
}
// @lc code=end

