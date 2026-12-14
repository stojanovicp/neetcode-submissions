public class Solution {
    public List<List<int>> Permute(int[] nums) {
        List<List<int>> permutations = new();
        permutations.Add(new List<int>());

        foreach(int number in nums)
        {
            List<List<int>> newPermutations = new();
            foreach(List<int> perm in permutations)
            {
                for(int i = 0; i <= perm.Count; i++)
                {
                    List<int> newPerm = new();
                    newPerm.AddRange(perm);
                    newPerm.Insert(i, number);
                    newPermutations.Add(newPerm);
                }
            }
            permutations = newPermutations;
        }

        return permutations;
    }
}
