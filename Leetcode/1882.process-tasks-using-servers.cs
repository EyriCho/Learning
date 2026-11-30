/*
 * @lc app=leetcode id=1882 lang=csharp
 *
 * [1882] Process Tasks Using Servers
 */

// @lc code=start
public class Solution {
    public int[] AssignTasks(int[] servers, int[] tasks) {
        PriorityQueue<int, int> freeQueue = new (Comparer<int>.Create((a, b) => 
            servers[a] == servers[b] ? a.CompareTo(b) : servers[a].CompareTo(servers[b])));
        PriorityQueue<(int time, int server), int> workingQueue = new();
        for (int i = 0; i < servers.Length; i++)
        {
            freeQueue.Enqueue(i, i);
        }

        int t = 0,
            s = 0;

        void ReleaseWorkingServer(int time)
        {
            while (workingQueue.Count > 0 &&
                workingQueue.Peek().time <= time)
            {
                (_, s) = workingQueue.Dequeue();
                freeQueue.Enqueue(s, s);
            }
        }
        int[] result = new int[tasks.Length];
        for (int i = 0; i < tasks.Length; i++)
        {
            t = Math.Max(t, i);
            ReleaseWorkingServer(t);
            if (freeQueue.Count == 0)
            {
                t = workingQueue.Peek().time;
                ReleaseWorkingServer(t);
            }

            s = freeQueue.Dequeue();
            workingQueue.Enqueue((t + tasks[i], s), t + tasks[i]);
            result[i] = s;
        }
        return result;
    }
}
// @lc code=end

