/*
 * @lc app=leetcode id=1352 lang=csharp
 *
 * [1352] Product of the Last K Numbers
 */

// @lc code=start
public class ProductOfNumbers {
    private List<int> prefix;

    public ProductOfNumbers() {
        prefix = new ();
        prefix.Add(1);
    }
    
    public void Add(int num) {
        if (num == 0)
        {
            prefix.Clear();
            prefix.Add(1);
        }
        else 
        {
            prefix.Add(prefix[^1] * num);
        }
    }
    
    public int GetProduct(int k) {
        if (k >= prefix.Count)
        {
            return 0;
        }

        return prefix[^1] / prefix[^(k + 1)];
    }
}

/**
 * Your ProductOfNumbers object will be instantiated and called as such:
 * ProductOfNumbers obj = new ProductOfNumbers();
 * obj.Add(num);
 * int param_2 = obj.GetProduct(k);
 */
// @lc code=end

