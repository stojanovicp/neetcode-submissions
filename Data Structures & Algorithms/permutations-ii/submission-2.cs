public class Solution {
    public List<List<int>> PermuteUnique(int[] nums) {
        Array.Sort(nums);
        
         List<List<int>> result = new();
        Backtracking(nums, new List<int>(), result, new HashSet<int>());
        return result;
    }
    private void Backtracking(int[] nums, List<int> currentPermutation, List<List<int>> result, HashSet<int> seenIndex)
    {
        if(currentPermutation.Count == nums.Length)
        {
            result.Add(new List<int>(currentPermutation));
            return;
        }

        for(int i = 0; i < nums.Length; i++)
        {
            if(seenIndex.Contains(i) || (i > 0 && nums[i] == nums[i-1] && !seenIndex.Contains(i-1)))
            {
                continue;
            }
            seenIndex.Add(i);
            currentPermutation.Add(nums[i]);
            Backtracking(nums, currentPermutation, result, seenIndex);
            currentPermutation.RemoveAt(currentPermutation.Count - 1);
            seenIndex.Remove(i);
        }
    }
}
