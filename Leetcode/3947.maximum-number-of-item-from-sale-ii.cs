/*
 * @lc app=leetcode id=3947 lang=csharp
 *
 * [3947] Maximum Number of Items From Sale II
 */

// @lc code=start
public class Solution {
    public int MaximumSaleItems(int[][] items, int budget) {
        int minPrice = 1_000_000_000,
            count = 0,
            result = 0;
        for (int i = 0; i < items.Length; i++)
        {
            minPrice = Math.Min(minPrice, items[i][1]);
        }

        int[] counts = new int[items.Length + 1],
            extras = new int[items.Length + 1];
        Array.Fill(extras, -1);
        PriorityQueue<(int c, int p), int> queue = new ();
        for (int i = 0; i < items.Length; i++)
        {
            counts[items[i][0]]++;
            if (items[i][1] >= minPrice * 2)
            {
                continue; 
            }

            queue.Enqueue((items[i][0], items[i][1]), items[i][1]);
        }

        (int f, int p) item = (0, 0);
        while (queue.Count > 0)
        {
            item = queue.Dequeue();
            if (item.p > budget)
            {
                break;
            }

            if (extras[item.f] < 0)
            {
                for (int m = item.f; m <= items.Length; m += item.f)
                {
                    extras[item.f] += counts[m];
                }
            }

            count = Math.Min(extras[item.f], budget / item.p);
            result += count * 2;
            budget -= count * item.p;
        }

        return result + budget / minPrice;
    }
}
// @lc code=end

