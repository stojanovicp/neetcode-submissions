public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int n = nums.Length;
        int[] products = new int[n];

        int prefixProduct = 1;
        for(int i = 0; i < n; i++)
        {
            products[i] = prefixProduct;
            prefixProduct *= nums[i];
        }

        int suffixTotal = 1;
        for(int i = n-1; i >= 0; i--)
        {
            products[i] *= suffixTotal;
            suffixTotal *= nums[i];
        }

        return products;
    }
}
