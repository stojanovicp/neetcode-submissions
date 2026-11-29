public class Solution {
    public int PivotIndex(int[] nums) {
        int n = nums.Length;

        int total = 0;
        for(int i = 0; i < n; i++)
        {
            total += nums[i];
        }

        int leftTotal = 0;

        for (int i = 0; i < n; i++)
        {
            if (leftTotal == total - nums[i] - leftTotal)
                return i;

            leftTotal += nums[i];
        }

        return -1;
    }
}