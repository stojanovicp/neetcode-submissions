public class Solution {
    public List<string> LetterCombinations(string digits) {
        if (string.IsNullOrEmpty(digits))
        {
            return new List<string>();
        }

        Dictionary<char, string> map = new()
        {
            { '2', "abc" },
            { '3', "def" },
            { '4', "ghi" },
            { '5', "jkl" },
            { '6', "mno" },
            { '7', "pqrs" },
            { '8', "tuv" },
            { '9', "wxyz" }
        };
        List<string> result = new();

        Combinations(0, digits, "", result, map);

        return result;
    }
    private void Combinations(int index, string digits, string combination, List<string> result, Dictionary<char, string> map)
    {
        if(index >= digits.Length)
        {
            result.Add(combination);
            return;
        }
        
        foreach(var c in map[digits[index]])
        {
            combination += c;
            Combinations(index + 1, digits, combination, result, map);
            combination = combination.Remove(combination.Length - 1);
        }
    }
}
