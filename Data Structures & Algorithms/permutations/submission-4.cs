public class Solution {
    public List<List<int>> Permute(int[] nums) {
        List<List<int>> result = new();
        Backtracking(nums, new List<int>(), result, new HashSet<int>());
        return result;
    }
    private void Backtracking(int[] nums, List<int> currentPermutation, List<List<int>> result, HashSet<int> seen)
    {
        if(currentPermutation.Count == nums.Length)
        {
            result.Add(new List<int>(currentPermutation));
            return;
        }

        for(int i = 0; i < nums.Length; i++)
        {
            if(seen.Add(nums[i]))
            {
                currentPermutation.Add(nums[i]);
                Backtracking(nums, currentPermutation, result, seen);
                currentPermutation.RemoveAt(currentPermutation.Count - 1);
                seen.Remove(nums[i]);
            }

            
        }
    }
}
