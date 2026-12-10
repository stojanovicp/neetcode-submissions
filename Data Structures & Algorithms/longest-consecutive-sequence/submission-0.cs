public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> seenNumbers = new();
        int longest = 0;
        
        foreach(int num in nums)
            seenNumbers.Add(num);
        
        foreach(int num in seenNumbers)
        {
            if(!seenNumbers.Contains(num-1))
            {
                longest = Math.Max(longest, FindLength(seenNumbers, num));
            }
        }
        return longest;
    }
    private int FindLength(HashSet<int> seen, int start)
    {
        int length = 0;
        int curr = start;

        while(seen.Contains(curr))
        {
            length++;
            curr++;
        }

        return length;
    }
}
