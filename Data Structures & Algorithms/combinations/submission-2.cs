public class Solution {
    public List<List<int>> Combine(int n, int k) {
        List<List<int>> result = new();

        Combinations(1, n, k, new List<int>(), result);
        
        return result;
    }

    private void Combinations(int index, int n, int k, List<int> list, List<List<int>> result)
    {
        if(list.Count == k)
        {
            result.Add(new List<int>(list));
            return;
        }
        if(index > n)
            return;
        
        int remainingNeeded = k - list.Count;

        for (int j = index; j <= n - remainingNeeded + 1; j++)
        {
            list.Add(j);
            Combinations(j+1, n, k, list, result);
            list.RemoveAt(list.Count - 1);
        }
    }
}