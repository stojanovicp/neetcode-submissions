public class Solution {
    public List<List<int>> CombinationSum(int[] nums, int target) {
        List<List<int>> result = new();

        FindCombinations(0, nums, target, new List<int>(), result);

        return result;
    }
    private void FindCombinations(int index, int[] nums, int remainingSum, List<int> currentCombination, List<List<int>> result)
    {
        if(remainingSum < 0)
            return;

        if(remainingSum == 0)
        {
            result.Add(new List<int>(currentCombination));
            return;
        }

        for(int i = index; i < nums.Length; i++)
        {
            currentCombination.Add(nums[i]);
            FindCombinations(i, nums, remainingSum - nums[i], currentCombination, result);
            currentCombination.RemoveAt(currentCombination.Count - 1);
        }
    }
}
