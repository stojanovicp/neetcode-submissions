public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        List<List<string>> result = new();

        Dictionary<string, List<string>> groups = new();

        for(int i = 0; i < strs.Length; i++)
        {   
            int[] map = new int[26];
            foreach(char c in strs[i])
            {
                map[c - 'a']++;
            }
            string key = string.Join(",", map);

            if(groups.ContainsKey(key))
            {
                groups[key].Add(strs[i]);
            }
            else
            {
                groups[key] = new List<string>();
                groups[key].Add(strs[i]);

                result.Add(groups[key]);
            }
        }

        return result;
    }
}
