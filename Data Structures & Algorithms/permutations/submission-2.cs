public class Solution {
    public List<List<int>> Permute(int[] nums) {
        List<List<int>> result = new();
        Backtracking(nums, new List<int>(), result);
        return result;
    }
    private void Backtracking(int[] nums, List<int> list, List<List<int>> result)
    {
        if(list.Count == nums.Length)
        {
            result.Add(new List<int>(list));
            return;
        }

        for(int i = 0; i < nums.Length; i++)
        {
            if(list.Contains(nums[i]))
                continue;

            list.Add(nums[i]);
            Backtracking(nums, list, result);
            list.RemoveAt(list.Count - 1);
        }
    }
}
