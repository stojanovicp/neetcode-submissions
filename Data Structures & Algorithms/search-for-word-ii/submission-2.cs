public class Solution {
    public class PrefixTree {
        private Dictionary<char, PrefixTree> children;
        private bool isWord;

        public PrefixTree() {
            children = new Dictionary<char, PrefixTree>();
            isWord = false;
        }
        
        public void Insert(string word) {
            PrefixTree current = this;
            foreach(char c in word)
            {
                if(!current.children.ContainsKey(c))
                    current.children[c] = new PrefixTree();

                current = current.children[c];
            }
            current.isWord = true;
        }
        
        public bool Search(string word) {
            PrefixTree current = this;
            foreach(char c in word)
            {
                if(!current.children.ContainsKey(c))
                    return false;

                current = current.children[c];
            }
            return current.isWord;
        }
        
        public bool StartsWith(string prefix) {
            PrefixTree current = this;
            foreach(char c in prefix)
            {
                if(!current.children.ContainsKey(c))
                    return false;

                current = current.children[c];
            }
            return true;
        }
    }

    public List<string> FindWords(char[][] board, string[] words) {
        PrefixTree trie = new();
        foreach(string word in words)
            trie.Insert(word);
        
        HashSet<string> result = new();
        for(int row = 0; row < board.Length; row++)
        {
            for(int col = 0; col < board[row].Length; col++)
            {
                FindWord(board, trie, "", row, col, result);
            }
        }
        return result.ToList();
    }

    private void FindWord(char[][] board, PrefixTree trie, string prefix, int row, int col, HashSet<string> result)
    {
        if(row < 0 || row >= board.Length || col < 0 || col >= board[row].Length || board[row][col] == '#')
            return;

        prefix = prefix + board[row][col];

        if(!trie.StartsWith(prefix))
            return;

        if(trie.Search(prefix))
        {
            result.Add(prefix);
        }
        
        char temp = board[row][col];
        board[row][col] = '#';

        FindWord(board, trie, prefix, row + 1, col, result);
        FindWord(board, trie, prefix, row, col + 1, result);
        FindWord(board, trie, prefix, row - 1, col, result);
        FindWord(board, trie, prefix, row, col - 1, result);

        board[row][col] = temp;
    }
}
