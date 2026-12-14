public class Solution {
    public List<List<int>> PermuteUnique(int[] nums) {
        Array.Sort(nums);

        return PermuteRecursive(0, nums);
    }
    private List<List<int>> PermuteRecursive(int index, int[] nums)
    {
        if(index == nums.Length)
        {
            List<List<int>> res = new List<List<int>>();
            res.Add(new List<int>());
            return res;
        }

        List<List<int>> newPermutations = new();
        HashSet<string> checkForDuplicates = new();

        List<List<int>> permutations = PermuteRecursive(index + 1, nums);

        foreach(List<int> perm in permutations)
        {
            for(int i = 0; i <= perm.Count; i++)
            {
                List<int> newPerm = new();
                newPerm.AddRange(perm);
                newPerm.Insert(i, nums[index]);
                string key = string.Join(",", newPerm);
                if(checkForDuplicates.Add(key))
                    newPermutations.Add(newPerm);
            }
        }

        return newPermutations;
    }
}