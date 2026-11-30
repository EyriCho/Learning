/*
 * @lc app=leetcode id=2409 lang=csharp
 *
 * [2409] Count Days Spent Together
 */

// @lc code=start
public class Solution {
    public int CountDaysTogether(string arriveAlice, string leaveAlice, string arriveBob, string leaveBob) {
        if (string.Compare(arriveAlice, leaveBob) > 0 ||
            string.Compare(arriveBob, leaveAlice) > 0)
        {
            return 0;
        }

        int[] monthes = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];

        int arriveAliceMonth = int.Parse(arriveAlice[0..2]),
            arriveAliceDay = int.Parse(arriveAlice[3..5]),
            leaveAliceMonth = int.Parse(leaveAlice[0..2]),
            leaveAliceDay = int.Parse(leaveAlice[3..5]),
            arriveBobMonth = int.Parse(arriveBob[0..2]),
            arriveBobDay = int.Parse(arriveBob[3..5]),
            leaveBobMonth = int.Parse(leaveBob[0..2]),
            leaveBobDay = int.Parse(leaveBob[3..5]);
        int result = 0;
        for (int m = 1; m <= monthes.Length; m++)
        {
            if (m < arriveAliceMonth ||
                m < arriveBobMonth)
            {
                continue;
            }

            if (m > leaveAliceMonth ||
                m > leaveBobMonth)
            {
                break;
            }

            for (int d = 1; d <= monthes[m - 1]; d++)
            {
                if (((m == arriveAliceMonth && d >= arriveAliceDay) || m > arriveAliceMonth) &&
                    (m < leaveAliceMonth || (m == leaveAliceMonth && d <= leaveAliceDay)) &&
                    ((m == arriveBobMonth && d >= arriveBobDay) || m > arriveBobMonth) &&
                    (m < leaveBobMonth || (m == leaveBobMonth && d <= leaveBobDay)))
                {
                    result++;
                }
            }
        }
        return result;
    }
}
// @lc code=end

