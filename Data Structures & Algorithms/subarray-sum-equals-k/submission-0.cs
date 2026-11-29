public class Solution {
    public int SubarraySum(int[] nums, int k) {
        Dictionary<int,int> prefixCounts = new();

        int count = 0;

        int prefixSum = 0;

        for(int i = 0; i < nums.Length; i++)
        {
            prefixSum += nums[i];

            if(prefixSum == k)
                count++;
            
            if(prefixCounts.ContainsKey(prefixSum - k))
                count += prefixCounts[prefixSum - k];

            if(prefixCounts.ContainsKey(prefixSum))
                prefixCounts[prefixSum]++;
            else
                prefixCounts[prefixSum] = 1;
        }

        return count;
    }
}