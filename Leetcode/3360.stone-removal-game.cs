/*
 * @lc app=leetcode id=3360 lang=csharp
 *
 * [3360] Stone Removal Game
 */

// @lc code=start
public class Solution {
    public bool CanAliceWin(int n) {
        int aliceTake = 10;
        while (aliceTake > 0)
        {
            if (n < aliceTake)
            {
                return false;
            }
            n -= aliceTake;
            aliceTake--;

            if (n < aliceTake)
            {
                return true;
            }
            n-= aliceTake;
            aliceTake--;
        }
        return false;
    }
}
// @lc code=end

