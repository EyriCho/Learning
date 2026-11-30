/*
 * @lc app=leetcode id=3934 lang=csharp
 *
 * [3934] Smallest Unique Subarray
 */

// @lc code=start
public class Solution {
    public int SmallestUniqueSubarray(int[] nums) {
        List<int[]> names = new ();
        names.Add(nums);

        int[] CreatePairs(int[] lastLevel, int shift)
        {
            Dictionary<(int, int), int> dict = new ();
            int count = 0;
            (int, int) pair = (0, 0);
            int[] rst = new int[lastLevel.Length - shift];
            for (int i = shift; i < lastLevel.Length; i++)
            {
                pair = (lastLevel[i - shift], lastLevel[i]);
                if (!dict.TryGetValue(pair, out int idx))
                {
                    dict[pair] = idx = count++;
                }

                rst[i - shift] = idx;
            }
            return rst;
        }

        int[] newPair = null;
        for (int half = 1; half * 2 <= nums.Length; half *= 2)
        {
            newPair = CreatePairs(names[^1], half);
            names.Add(newPair);
        }

        bool Found(int length)
        {
            int k = 31 - BitOperations.LeadingZeroCount((uint)length);
            int[] pairs = CreatePairs(names[k], length - (1 << k));
            Array.Sort(pairs);
            for (int i = 0; i < pairs.Length; i++)
            {
                if ((i == 0 || pairs[i] != pairs[i - 1]) &&
                    (i + 1 == pairs.Length || pairs[i] != pairs[i + 1]))
                {
                    return true;
                }
            }
            return false;
        }

        int l = 1, r = nums.Length,
            m = 0;
        while (l < r)
        {
            m = (l + r) >> 1;
            if (Found(m))
            {
                r = m;
            }
            else
            {
                l = m + 1;
            }
        }
        return l;
    }
}
// @lc code=end

