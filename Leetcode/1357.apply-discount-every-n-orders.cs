/*
 * @lc app=leetcode id=1357 lang=csharp
 *
 * [1357] Apply Discount Every n Orders
 */

// @lc code=start
public class Cashier {

    private Dictionary<int, int> productDict;
    private int customerCount;
    private int discountCustomer;
    private double discount;
    
    public Cashier(int n, int discount, int[] products, int[] prices) {
        this.discount = (100D - discount) / 100D;
        this.customerCount = 0;
        this.discountCustomer = n;
        productDict = new ();
        for (int i = 0; i < products.Length; i++)
        {
            productDict[products[i]] = prices[i];
        }
        
    }
    
    public double GetBill(int[] product, int[] amount) {
        customerCount++;
        double result = 0D;
        for (int i = 0; i < product.Length; i++)
        {
            result += productDict[product[i]] * amount[i];
        }

        if (customerCount == discountCustomer)
        {
            result *= discount;
            customerCount = 0;
        }
        return result;
    }
}

/**
 * Your Cashier object will be instantiated and called as such:
 * Cashier obj = new Cashier(n, discount, products, prices);
 * double param_1 = obj.GetBill(product,amount);
 */
// @lc code=end

