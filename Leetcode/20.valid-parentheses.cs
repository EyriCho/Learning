/*
 * @lc app=leetcode id=20 lang=csharp
 *
 * [20] Valid Parentheses
 */

// @lc code=start
public class Solution {
    public bool IsValid(string s) {
        Stack stack = new Stack<char>();
        
        Dictionary<char, char> dict = new () 
        {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
        };
        
        foreach(char c in s)
        {
            if (!dict.ContainsKey(c))
            {
                stack.Push(c);
            }
            else
            {
                if (stack.Count == 0)
                {
                    return false;
                }
                
                if (dict[c] != stack.Pop())
                {
                    return false;
                }
            }
        }
        
        return stack.Count == 0;
    }
}
// @lc code=end

