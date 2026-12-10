public class Solution {
    public class UnionFind
    {
        private Dictionary<int,int> parent;
        private Dictionary<int,int> rank;

        public UnionFind(int n)
        {
            this.parent = new();
            this.rank = new();

            for(int i = 0; i < n; i++)
            {
                parent[i] = i;
                rank[i] = 0;
            }
        }

        public int FindParent(int current)
        {
            if(current != parent[current])
            {
                parent[current] = FindParent(parent[current]); 
            }
            return parent[current];
        }

        public void Union(int node1, int node2)
        {
            int parent1 = FindParent(node1);
            int parent2 = FindParent(node2);

            if(parent1 == parent2)
                return;
            
            if(rank[parent1] > rank[parent2])
            {
                parent[parent2] = parent1;
            }
            else if(rank[parent1] < rank[parent2])
            {
                parent[parent1] = parent2;
            }
            else
            {
                rank[parent1]++;
                parent[parent2] = parent1;
            }
        }
    }

    public List<List<string>> AccountsMerge(List<List<string>> accounts) {
        UnionFind uf = new(accounts.Count);
        Dictionary<string, int> mails = new();

        for (int i = 0; i < accounts.Count; i++)
        {
            for (int j = 1; j < accounts[i].Count; j++)
            {
                string email = accounts[i][j];

                if (mails.ContainsKey(email))
                {
                    uf.Union(i, mails[email]);
                }
                else
                {
                    mails[email] = i;
                }
            }
        }

        Dictionary<int, HashSet<string>> groupedEmails = new();

        for (int i = 0; i < accounts.Count; i++)
        {
            int root = uf.FindParent(i);

            if (!groupedEmails.ContainsKey(root))
                groupedEmails[root] = new HashSet<string>();

            for(int j = 1; j < accounts[i].Count; j++)
            {
                string email = accounts[i][j];

                groupedEmails[root].Add(email);
            }
        }

        List<List<string>> result = new();

        foreach(var group in groupedEmails)
        {
            int root = group.Key;

            List<string> sortedEmails = new(group.Value);
            sortedEmails.Sort();

            List<string> mergedAccount = new();
            mergedAccount.Add(accounts[root][0]);
            mergedAccount.AddRange(sortedEmails);

            result.Add(mergedAccount);
        }
        
        return result;
    }

    private void MergeSorted(List<List<string>> accounts, int first, int second)
    {
        string name = accounts[first][0];

        accounts[first].RemoveAt(0);
        accounts[second].RemoveAt(0);

        HashSet<string> mails = new HashSet<string>(accounts[first]);

        mails.UnionWith(accounts[second]);

        List<string> newList = new List<string>();
        List<string> mailsList = new List<string>();

        mailsList = mails.ToList();
        mailsList.Sort();

        newList.Add(name);
        newList.AddRange(mailsList);

        accounts[first] = newList;

        accounts.RemoveAt(second);
    }
}