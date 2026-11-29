
public class Solution
{
    private class PrefixTree
    {
        public Dictionary<char, PrefixTree> Children { get; } = new();
        public string Word { get; set; }

        public void Insert(string word)
        {
            PrefixTree current = this;

            foreach (char c in word)
            {
                if (!current.Children.ContainsKey(c))
                    current.Children[c] = new PrefixTree();

                current = current.Children[c];
            }

            current.Word = word;
        }
    }

    public List<string> FindWords(char[][] board, string[] words)
    {
        PrefixTree trie = new();

        foreach (string word in words)
            trie.Insert(word);

        List<string> result = new();

        for (int row = 0; row < board.Length; row++)
        {
            for (int col = 0; col < board[row].Length; col++)
            {
                FindWordDFS(board, row, col, trie, result);
            }
        }

        return result;
    }

    private void FindWordDFS(
        char[][] board,
        int row,
        int col,
        PrefixTree current,
        List<string> result)
    {
        if (row < 0 || row >= board.Length ||
            col < 0 || col >= board[row].Length)
            return;

        char c = board[row][col];

        if (c == '#' || !current.Children.ContainsKey(c))
            return;

        PrefixTree next = current.Children[c];

        if (next.Word != null)
        {
            result.Add(next.Word);
            next.Word = null;
        }

        board[row][col] = '#';

        FindWordDFS(board, row + 1, col, next, result);
        FindWordDFS(board, row - 1, col, next, result);
        FindWordDFS(board, row, col + 1, next, result);
        FindWordDFS(board, row, col - 1, next, result);

        board[row][col] = c;
    }
}
