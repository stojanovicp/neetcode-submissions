public class Solution {
    public List<List<int>> Subsets(int[] nums) {
        List<List<int>> result = new();

        Backtracking(nums, 0, new List<int>(), result);

        return result;
    }

    private void Backtracking(int[] nums, int index, List<int> list, List<List<int>> result)
    {
        if(index >= nums.Length)
        {
            result.Add(new List<int>(list));
            return;
        }

        list.Add(nums[index]);

        Backtracking(nums, index + 1, list, result);

        list.RemoveAt(list.Count - 1);

        Backtracking(nums, index + 1, list, result);
    }
}
