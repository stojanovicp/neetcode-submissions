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
