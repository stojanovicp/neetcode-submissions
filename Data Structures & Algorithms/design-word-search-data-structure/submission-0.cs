public class WordDictionary {
    private Dictionary<char, WordDictionary> children;
    private bool isWord;

    public WordDictionary() {
        children = new();
        isWord = false;
    }
    
    public void AddWord(string word) {
        WordDictionary current = this;

        foreach(char c in word)
        {
            if(!current.children.ContainsKey(c))
                current.children[c] = new WordDictionary();

            current = current.children[c];
        }
        current.isWord = true;
    }
    
    public bool Search(string word) {
        return DFS(this, 0, word);
    }

    private bool DFS(WordDictionary current, int index, string word)
    {
        if(index == word.Length)
            return current.isWord;

        if(word[index] == '.')
        {
            bool found = false;
            foreach(WordDictionary branch in current.children.Values)
                found = found || DFS(branch, index + 1, word);

            return found;
        }

        if(current.children.ContainsKey(word[index]))
            return DFS(current.children[word[index]], index + 1, word);
        
        return false;
    }
}
