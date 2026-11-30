/*
 * @lc app=leetcode id=2076 lang=csharp
 *
 * [2076] Process Restricted Friend Requests
 */

// @lc code=start
public class Solution {
    public bool[] FriendRequests(int n, int[][] restrictions, int[][] requests) {
        int[] groups = Enumerable.Range(0, n).ToArray();
        bool[] result = new bool[requests.Length];
        
        int FindGroup(int num)
        {
            return groups[num] = (groups[num] == num) ? num : FindGroup(groups[num]);
        }

        int xGroup = 0, yGroup = 0,
            uGroup = 0, vGroup = 0;
        bool isSuccess = true;
        for (int i = 0; i < requests.Length; i++)
        {
            uGroup = FindGroup(requests[i][0]);
            vGroup = FindGroup(requests[i][1]);
            
            if (uGroup == vGroup)
            {
                result[i] = true;
                continue;
            }

            isSuccess = true;
            foreach (int[] restriction in restrictions)
            {
                xGroup = FindGroup(restriction[0]);
                yGroup = FindGroup(restriction[1]);
                if ((xGroup == uGroup && yGroup == vGroup) ||
                    (xGroup == vGroup && yGroup == uGroup))
                {
                    isSuccess = false;
                    break;
                }
            }

            if (isSuccess)
            {
                result[i] = true;
                groups[uGroup] = vGroup;
            }
        }

        return result;
    }
}
// @lc code=end

