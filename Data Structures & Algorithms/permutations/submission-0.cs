public class Solution {
    public List<List<int>> Permute(int[] nums) {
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
        List<List<int>> permutations = PermuteRecursive(index + 1, nums);

        foreach(List<int> permutation in permutations)
        {
            for(int i = 0; i <= permutation.Count; i++)
            {
                List<int> newPermutation = new();
                newPermutation.AddRange(permutation);
                newPermutation.Insert(i, nums[index]);
                newPermutations.Add(newPermutation);
            }
        }

        return newPermutations;
    }
}
